using System.ComponentModel;
using Microsoft.EntityFrameworkCore;
using Zk.Core;
using Zk.Core.Enums;
using Zk.Core.ISpringieService;
using Zk.Core.Legacy;
using Zk.Data;
using Zk.Data.Ef.Account;
using Zk.Data.Ef.Polls;
using Zk.Data.Ef.WHR;
using Zk.Core.Domain.PlanetWars;
using Zk.Core.Domain.PlanetWars.Planets;

namespace Zk.Server.Services;

public class AccountService(ZkDataContext db)
{
    /// <summary>
    /// Fetch an <see cref="Account"/> instance by the account name
    /// </summary>
    /// <remarks>Case insensitive</remarks>
    /// <param name="name"></param>
    /// <returns></returns>
    public async Task<Account?> GetAccountByNameAsync(string name) =>
        await db.Accounts.FirstOrDefaultAsync(x => EF.Functions.ILike(x.Name, name));

    /// <summary>
    /// Verify if the given login and password hash match an existing account, and return it if so.
    /// </summary>
    /// <param name="login"></param>
    /// <param name="passwordHash"></param>
    /// <returns></returns>
    public async Task<Account?> AccountVerifyAsync(string login, string passwordHash)
    {
        Account? acc = await db.Accounts.FirstOrDefaultAsync(x => !x.IsDeleted && EF.Functions.ILike(x.Name, login));

        if (acc != null && VerifyPassword(acc, passwordHash))
            return acc;

        return null;
    }

    public PlayerRating GetRating(Account acc, RatingCategory category) =>
        RatingSystems.GetRatingSystem(category).GetPlayerRating(acc.AccountID);

    public float GetBalancerRating(Account acc, RatingCategory category) =>
        GetRating(acc, category).Elo - Math.Max(GlobalConst.MAX_LEVEL_FOR_MALUS - acc.Level, 0) * GlobalConst.MAX_MALUS /
        GlobalConst.MAX_LEVEL_FOR_MALUS;

    public PlayerRating GetBestRating(Account acc)
    {
        PlayerRating casual = RatingSystems.GetRatingSystem(RatingCategory.Casual).GetPlayerRating(acc.AccountID);
        PlayerRating mm = RatingSystems.GetRatingSystem(RatingCategory.MatchMaking).GetPlayerRating(acc.AccountID);
        PlayerRating pw = RatingSystems.GetRatingSystem(RatingCategory.Planetwars).GetPlayerRating(acc.AccountID);

        if ((casual.LadderElo >= mm.LadderElo || mm.Rank == int.MaxValue) && casual.Rank < int.MaxValue) return casual;
        if ((mm.LadderElo >= casual.LadderElo || casual.Rank == int.MaxValue) && mm.Rank < int.MaxValue) return mm;
        //ignore pw

        return WholeHistoryRating.DefaultRating;
    }

    public bool VerifyPassword(Account acc, string passwordHash) =>
        !string.IsNullOrEmpty(acc.PasswordBcrypt) && BCrypt.Net.BCrypt.Verify(passwordHash, acc.PasswordBcrypt);

    public void SetPasswordHashed(Account acc, string passwordHash) =>
        acc.PasswordBcrypt = string.IsNullOrEmpty(passwordHash) ? null : BCrypt.Net.BCrypt.HashPassword(passwordHash, 4);

    // Not too sure what this does. Seems a bit scary.
    public void SetPasswordPlain(Account acc, string passwordPlain) =>
        SetPasswordHashed(acc, Utils.HashLobbyPassword(passwordPlain));

    /// <summary>
    /// Check the database asynchronously for accounts that share the same footprint.
    /// </summary>
    /// <remarks>Despite being async, this is a relatively heavy lookup. Use sparingly</remarks>
    public async Task<List<Account>> GetSmurfs(Account acc)
    {
        string[] ignoredIps = ["127.0.0.1", "127.0.1.1", "94.23.170.70", "78.46.100.157"];

        List<string> validInstallIds = acc.AccountUserIDs
            .Where(x => !string.IsNullOrEmpty(x.InstallID) && x.InstallID != "0")
            .Select(x => x.InstallID)
            .ToList();

        List<long> validUserIds = acc.AccountUserIDs
            .Select(x => x.UserID)
            .ToList();

        List<string> validIps = acc.AccountIPs
            .Where(x => !ignoredIps.Contains(x.IP))
            .Select(x => x.IP)
            .ToList();

        return await db.Accounts
            .AsNoTracking() // Performance win: Disables EF change tracking since this is a read-only query
            .Where(x => x.AccountID != acc.AccountID && (
                x.AccountIPs.Any(ip => validIps.Contains(ip.IP)) ||
                x.AccountUserIDs.Any(id => validUserIds.Contains(id.UserID) ||
                                           (!string.IsNullOrEmpty(id.InstallID) && validInstallIds.Contains(id.InstallID)))
            ))
            .ToListAsync();
    }

    public bool CanAppoint(Account acc, Account targetAccount, RoleType roleType)
    {
        if (targetAccount.AccountID != acc.AccountID && targetAccount.FactionID == acc.FactionID &&
            (!roleType.IsClanOnly || targetAccount.ClanID == acc.ClanID) &&
            (roleType.RestrictFactionID == null || roleType.RestrictFactionID == acc.FactionID))
        {
            return acc.AccountRolesByAccountID.Any(x =>
                x.RoleType.RoleTypeHierarchiesByMasterRoleTypeID.Any(y =>
                    y.CanAppoint && y.SlaveRoleTypeID == roleType.RoleTypeID));
        }

        return false;
    }

    public bool CanRecall(Account acc, Account targetAccount, RoleType roleType)
    {
        if (targetAccount.AccountID != acc.AccountID && targetAccount.FactionID == acc.FactionID &&
            (!roleType.IsClanOnly || targetAccount.ClanID == acc.ClanID))
        {
            return
                acc.AccountRolesByAccountID.Any(x =>
                    x.RoleType.RoleTypeHierarchiesByMasterRoleTypeID.Any(y =>
                        y.CanRecall && y.SlaveRoleTypeID == roleType.RoleTypeID));
        }

        return false;
    }

    public bool CanPlayerPlanetWars(Account acc) =>
        acc.FactionID != null && acc.Level >= GlobalConst.MIN_PLANET_WARS_LEVEL &&
        GetBestRating(acc).LadderElo > GlobalConst.MIN_PLANET_WARS_ELO;


    public bool CanSetPriority(Account acc, PlanetStructure ps)
    {
        if (acc.Faction == null) return false;
        if (ps.Planet.OwnerFactionID == acc.FactionID && HasFactionRight(acc, x => x.RightSetEnergyPriority)) return true;
        return acc.ClanID != null && ps.Account.ClanID == acc.ClanID &&
               HasClanRight(acc, x => x.RightSetEnergyPriority);
    }

    public bool CanSetStructureTarget(Account acc, PlanetStructure ps)
    {
        if (acc.Faction == null) return false;
        if (ps.OwnerAccountID == acc.AccountID || ps.Planet.OwnerAccountID == acc.AccountID)
            return true; // owner of planet or owner of structure
        return ps.Planet.OwnerFactionID == acc.FactionID && HasFactionRight(acc, x => x.RightDropshipQuota > 0);
    }

    public bool CanVoteRecall(Account acc, Account targetAccount, RoleType roleType) =>
        acc.Level >= GlobalConst.MIN_LEVEL_FOR_FORUM_VOTE && roleType.IsVoteable && targetAccount.FactionID == acc.FactionID &&
        (!roleType.IsClanOnly || targetAccount.ClanID == acc.ClanID);

    public void CheckLevelUp(Account acc)
    {
        while (acc.Xp > GetXpForLevel(acc.Level + 1)) acc.Level++;
    }

    public int GetBomberCapacity(Account acc)
    {
        if (acc.Faction == null) return 0;
        return GlobalConst.DEFAULT_BOMBER_CAPACITY +
               (acc.Faction.Planets.SelectMany(x => x.PlanetStructures).Where(x => x.IsActive)
                   .Sum(x => x.StructureType.EffectBomberCapacity) ?? 0);
    }

    public double GetBomberQuota(Account acc, PlayerMetagameProfile profile)
    {
        if (profile.PwBombersProduced < profile.PwBombersUsed) profile.PwBombersUsed = profile.PwBombersProduced;

        return GetQuota(acc, profile, x => x.PwBombersProduced, x => x.PwBombersUsed, x => x.RightBomberQuota, x => x.Bombers);
    }

    public double GetBombersAvailable(Account acc, PlayerMetagameProfile profile)
    {
        if (acc.Faction != null) return Math.Min(GetBomberQuota(acc, profile), acc.Faction.Bombers);
        return 0;
    }

    public int GetDropshipCapacity(Account acc)
    {
        if (acc.Faction == null) return 0;
        return GlobalConst.DEFAULT_DROPSHIP_CAPACITY +
               (acc.Faction.Planets.SelectMany(x => x.PlanetStructures).Where(x => x.IsActive)
                   .Sum(x => x.StructureType.EffectDropshipCapacity) ?? 0);
    }


    public double GetDropshipQuota(Account acc, PlayerMetagameProfile p)
    {
        if (p.PwDropshipsProduced < p.PwDropshipsUsed) p.PwDropshipsUsed = p.PwDropshipsProduced;

        return GetQuota(acc, p, x => x.PwDropshipsProduced, x => x.PwDropshipsUsed, x => x.RightDropshipQuota,
            x => x.Dropships);
    }

    public double GetDropshipsAvailable(Account acc, PlayerMetagameProfile p)
    {
        if (acc.Faction == null) return 0;

        double q = GetDropshipQuota(acc, p);
        return Math.Min(q, acc.Faction.Dropships);
    }

    public double GetMetalAvailable(Account acc, PlayerMetagameProfile p)
    {
        if (acc.Faction != null)
            return Math.Min(GetMetalQuota(acc, p), acc.Faction.Metal);

        return 0;
    }

    public double GetMetalQuota(Account acc, PlayerMetagameProfile profile)
    {
        if (profile.PwMetalProduced < profile.PwMetalUsed) profile.PwMetalUsed = profile.PwMetalProduced;

        return GetQuota(acc, profile, x => x.PwMetalProduced, x => x.PwMetalUsed, x => x.RightMetalQuota, x => x.Metal);
    }

    public double GetQuota(Account acc,
        PlayerMetagameProfile profile,
        Func<PlayerMetagameProfile, double> producedSelector,
        Func<PlayerMetagameProfile, double> usedSelector,
        Func<RoleType, double?> quotaSelector,
        Func<Faction, double> factionResources)
    {
        double total = producedSelector(profile) - usedSelector(profile);
        if (total < 0) total = 0;

        if (acc.Faction == null)
            return Math.Floor(total);

        double factionQratio = Math.Min(1, acc.AccountRolesByAccountID
            .Where(x => !x.RoleType.IsClanOnly)
            .Select(x => x.RoleType)
            .Max(quotaSelector) ?? 0);

        double facRes = factionResources(acc.Faction);

        if (factionQratio >= 0) total += facRes * factionQratio;

        return Math.Floor(total);
    }

    public double GetWarpAvailable(Account acc, PlayerMetagameProfile p)
    {
        if (acc.Faction != null)
            return Math.Min(GetWarpQuota(acc, p), acc.Faction.Warps);

        return 0;
    }

    public double GetWarpQuota(Account acc, PlayerMetagameProfile profile)
    {
        if (profile.PwWarpProduced < profile.PwWarpUsed) profile.PwWarpUsed = profile.PwWarpProduced;

        return GetQuota(acc, profile, x => x.PwWarpProduced, x => x.PwWarpUsed, x => x.RightWarpQuota, x => x.Warps);
    }

    public static int GetXpForLevel(int level)
    {
        if (level < 0) return 0;
        return level * 80 + 20 * level * level;
    }

    public double GetLevelUpRatio(Account acc) =>
        (acc.Xp - GetXpForLevel(acc.Level)) / (double)(GetXpForLevel(acc.Level + 1) - GetXpForLevel(acc.Level));

    public bool HasClanRight(Account acc, Func<RoleType, bool> test) =>
        acc.AccountRolesByAccountID.Where(x => x.RoleType.IsClanOnly).Select(x => x.RoleType).Any(test);

    public bool HasFactionRight(Account acc, Func<RoleType, bool> test) =>
        acc.AccountRolesByAccountID.Where(x => !x.RoleType.IsClanOnly).Select(x => x.RoleType).Any(test);

    public void ProduceBombers(Account acc, PlayerMetagameProfile profile, double count)
    {
        profile.PwBombersProduced += count;

        if (acc.Faction == null) return;
        acc.Faction.Bombers += count;

        if (profile.PwBombersUsed > profile.PwBombersProduced) profile.PwBombersUsed = profile.PwBombersProduced;
    }

    public void ProduceDropships(Account acc, PlayerMetagameProfile profile, double count)
    {
        profile.PwDropshipsProduced += count;

        if (acc.Faction == null) return;
        acc.Faction.Dropships += count;

        if (profile.PwDropshipsProduced < profile.PwDropshipsUsed) profile.PwDropshipsUsed = profile.PwDropshipsProduced;
    }


    public void ProduceMetal(Account acc, PlayerMetagameProfile profile, double count)
    {
        profile.PwMetalProduced += count;

        if (acc.Faction == null) return;
        acc.Faction.Metal += count;

        if (profile.PwMetalUsed > profile.PwMetalProduced) profile.PwMetalUsed = profile.PwMetalProduced;
    }

    public void ProduceWarps(Account acc, PlayerMetagameProfile profile, double count)
    {
        profile.PwWarpProduced += count;

        if (acc.Faction == null) return;
        acc.Faction.Warps += count;

        if (profile.PwWarpUsed > profile.PwWarpProduced) profile.PwWarpUsed = profile.PwWarpProduced;
    }

    /// <summary>
    /// Todo distribute among clan and faction members
    /// </summary>
    public void ResetQuotas(PlayerMetagameProfile p)
    {
        p.PwBombersProduced = 0;
        p.PwBombersUsed = 0;
        p.PwDropshipsProduced = 0;
        p.PwDropshipsUsed = 0;
        p.PwMetalProduced = 0;
        p.PwMetalUsed = 0;
    }

    public void SpendPwAttackCharge(PlayerMetagameProfile p)
    {
        if (p.PwAttackCharges > 0) p.PwAttackCharges--;
        p.PwLastChargeChange = DateTime.UtcNow;
    }

    public void GrantPwAttackCharge(PlayerMetagameProfile p, int maxCharges)
    {
        if (maxCharges <= 0) return;
        if (p.PwAttackCharges >= maxCharges) return;
        p.PwAttackCharges++;
        p.PwLastChargeChange = DateTime.UtcNow;
    }

    public void SpendBombers(Account acc, PlayerMetagameProfile p, double count)
    {
        p.PwBombersUsed += count;

        if (acc.Faction == null) return;
        acc.Faction.Bombers -= count;

        if (p.PwBombersUsed > p.PwBombersProduced) p.PwBombersUsed = p.PwBombersProduced;
    }

    public void SpendDropships(Account acc, PlayerMetagameProfile p, double count)
    {
        p.PwDropshipsUsed += count;

        if (acc.Faction == null) return;
        acc.Faction.Dropships -= count;

        if (p.PwDropshipsProduced < p.PwDropshipsUsed) p.PwDropshipsUsed = p.PwDropshipsProduced;
    }

    public void SpendMetal(Account acc, PlayerMetagameProfile p, double count)
    {
        p.PwMetalUsed += count;

        if (acc.Faction == null) return;
        acc.Faction.Metal -= count;

        if (p.PwMetalUsed > p.PwMetalProduced) p.PwMetalUsed = p.PwMetalProduced;
    }

    public void SpendWarps(Account acc, PlayerMetagameProfile p, double count)
    {
        p.PwWarpUsed += count;

        if (acc.Faction == null) return;
        acc.Faction.Warps -= count;

        if (p.PwWarpUsed > p.PwWarpProduced) p.PwWarpUsed = p.PwWarpProduced;
    }

    public static IEnumerable<Poll> ValidPolls(Account acc, ZkDataContext db)
    {
        int? clanID = acc?.ClanID;
        int? facID = acc?.FactionID;

        // block too low level
        if (acc?.Level < GlobalConst.MIN_LEVEL_FOR_FORUM_VOTE) return new List<Poll>();

        return
            db.Polls.Where(x =>
                (x.ExpireBy == null || x.ExpireBy > DateTime.UtcNow) &&
                (x.RestrictClanID == null || x.RestrictClanID == clanID) &&
                (x.RestrictFactionID == null || x.RestrictFactionID == facID));
    }

    // TODO: Maybe move this into a setter in Account.cs?
    public void SetName(Account acc, string value)
    {
        if (!string.IsNullOrEmpty(acc.Name) && !string.IsNullOrEmpty(value) && acc.Name != value)
        {
            List<string> userAliases = [];

            if (!string.IsNullOrEmpty(acc.Aliases))
                userAliases = [..acc.Aliases.Split(',')];

            if (!userAliases.Contains(acc.Name))
                userAliases.Add(acc.Name);

            acc.Aliases = string.Join(",", userAliases.ToArray());
        }

        acc.Name = value;
    }

    public void SetAvatar(Account acc)
    {
        if (!string.IsNullOrEmpty(acc.Avatar)) return;

        var rand = new Random();
        List<Avatar> avatars = Avatar.GetCachedList(db);
        if (avatars.Count != 0)
            acc.Avatar = avatars[rand.Next(avatars.Count)].AvatarName;
    }

    public bool CanEditWiki(Account acc) => acc.Level >= GlobalConst.WIKI_EDIT_LEVEL;

    public static bool IsValidLobbyName(string name) =>
        !string.IsNullOrEmpty(name) && name.Length <= GlobalConst.MAX_USERNAME_LENGTH &&
        name.All(Utils.ValidLobbyNameCharacter);


    public enum BadgeType
    {
        [Description("Exceedingly high level")]
        player_level = 0,
        [Description("Top 3 player")] player_elo = 1,
        [Description("Bronze donator")] donator_0 = 2,
        [Description("Silver donator")] donator_1 = 3,
        [Description("Gold donator")] donator_2 = 4,
        [Description("Diamond donator")] donator_3 = 8,
        [Description("Content contributor")] dev_content = 5,
        [Description("Game developer")] dev_game = 6,
        [Description("Lead developer")] dev_adv = 7
    }

    public int GetIconLevel(Account acc)
    {
        return Math.Max(0,
            Math.Min(7,
                (int)Math.Floor(
                    (-0.12 / Math.Cosh((acc.Level - 61.9) / 7.08) + 1) * 2.93 * Math.Log(Math.Exp(-2.31) * acc.Level + 1) -
                    0.89 / Math.Cosh((acc.Level - 28.55) / 3.4) + 0.002)));
    }

    /// <summary>
    /// Gets account name without extension
    /// </summary>
    public string GetIconName(Account acc)
    {
        int clampedLevel = GetIconLevel(acc);
        //0, 5, 10, 20, 35, 50, 75, 100 -> 0, 1, 2, 3, 4, 5, 6, 7

        int clampedSkill = acc.Rank;

        return $"{clampedLevel}_{clampedSkill}";
    }

    public List<BadgeType> GetBadges(Account acc)
    {
        var ret = new List<BadgeType>();
        if (acc.Level > 200) ret.Add(BadgeType.player_level);
        if (GetRating(acc, RatingCategory.MatchMaking).Rank <= 3 || GetRating(acc, RatingCategory.Casual).Rank <= 3)
            ret.Add(BadgeType.player_elo);
        // int total = acc.HasKudos ? acc.KudosDonated : 0;

        /*
        switch (total)
        {
            case >= GlobalConst.KUDOS_FOR_DIAMOND:
                ret.Add(BadgeType.donator_3);
                break;
            case >= GlobalConst.KUDOS_FOR_GOLD:
                ret.Add(BadgeType.donator_2);
                break;
            case >= GlobalConst.KUDOS_FOR_SILVER:
                ret.Add(BadgeType.donator_1);
                break;
            case >= GlobalConst.KUDOS_FOR_BRONZE:
                ret.Add(BadgeType.donator_0);
                break;
        }
        */

        switch (acc.DevLevel)
        {
            case >= DevLevel.CoreDeveloper:
                ret.Add(BadgeType.dev_adv);
                break;
            case >= DevLevel.Developer:
                ret.Add(BadgeType.dev_game);
                break;
            case >= DevLevel.Contributor:
                ret.Add(BadgeType.dev_content);
                break;
        }

        return ret.OrderByDescending(x => (int)x).ToList();
    }

    public LadderItem ToLadderItem(Account acc)
    {
        return new LadderItem
        {
            Name = acc.Name, Clan = acc.Clan?.Shortcut, Icon = GetIconName(acc), AccountID = acc.AccountID, Level = acc.Level,
            IsAdmin = acc.AdminLevel >= AdminLevel.Moderator, Country = acc.Country
        };
    }

    public void VerifyAndAddDlc(Account acc, List<ulong>? dlcs)
    {
        if (dlcs == null || dlcs.Count == 0) return;
        List<ulong> dlcList = [];
        if (!string.IsNullOrEmpty(acc.PurchasedDlc)) dlcList = acc.PurchasedDlc.Split(',').Select(ulong.Parse).ToList();

        foreach (ulong newdlc in dlcs.Where(x => !dlcList.Contains(x)))
        {
            if (acc.SteamID == null || !GlobalConst.DlcToKudos.TryGetValue(newdlc, out int kudos)) continue;

            bool steamidparse = ulong.TryParse(acc.SteamID, out ulong steamId);
            if (!steamidparse) throw new InvalidOperationException("SteamID parsing error");

            // TODO: Fix
            if (!new SteamWebApi(6767, "fard").CheckAppOwnership(steamId, newdlc)) continue;

            var contrib = new Contribution
            {
                AccountID = acc.AccountID,
                KudosValue = kudos,
                ItemName = "Zero-K",
                IsSpringContribution = false,
                Comment = "Steam DLC",
                OriginalCurrency = "USD",
                OriginalAmount = kudos / 10,
                Euros = 0.8 * (kudos / 10), // USD to EUR
                EurosNet = 0.5 * (kudos / 10), // USD to EUR, VAT, steam share
                Time = DateTime.Now,
                Name = acc.Name,
                ContributionJarID = GlobalConst.SteamContributionJarId
            };
            acc.ContributionsByAccountID.Add(contrib);
            acc.HasKudos = true;
            dlcList.Add(newdlc);
        }

        acc.PurchasedDlc = string.Join(",", dlcList);
    }

    // todo: remove this bullshit
    public UserProfile ToUserProfile(Account acc, PlayerMetagameProfile p)
    {
        return new UserProfile
        {
            Name = acc.Name,
            Awards =
                acc.AccountBattleAwards.GroupBy(x => x.AwardKey).Select(x => new UserProfile.UserAward
                        { AwardKey = x.Key, Collected = x.Count() })
                    .ToList(),
            Badges = GetBadges(acc).Select(x => x.ToString()).ToList(),
            EffectiveElo = (int)Math.Round(GetRating(acc, RatingCategory.Casual).LadderElo),
            EffectivePwElo = (int)Math.Round(GetRating(acc, RatingCategory.Planetwars).LadderElo),
            EffectiveMmElo = (int)Math.Round(GetRating(acc, RatingCategory.MatchMaking).LadderElo),
            // Kudos = acc.KudosGained,
            Level = acc.Level,
            LevelUpRatio = GetLevelUpRatio(acc).ToString("F2"),
            Rank = acc.Rank,
            RankUpRatio = Ranks.GetRankProgress(acc).ToString("F2"),
            PwBombers = GetBombersAvailable(acc, p).ToString("F2"),
            PwDropships = GetDropshipsAvailable(acc, p).ToString("F2"),
            PwMetal = GetMetalAvailable(acc, p).ToString("F2"),
            PwWarpcores = GetWarpAvailable(acc, p).ToString("F2"),
        };
    }
}

// TODO: this too
public class UserProfile
{
    public class UserAward
    {
        public string AwardKey { get; set; }
        public int Collected { get; set; }
    }

    public string Name { get; set; }
    public List<UserAward> Awards { get; set; } = new List<UserAward>();
    public List<string> Badges { get; set; } = new List<string>();

    public int Level { get; set; }
    public string LevelUpRatio { get; set; }

    public int Rank { get; set; }
    public string RankUpRatio { get; set; }

    public int EffectiveElo { get; set; }
    public int EffectiveMmElo { get; set; }
    public int EffectivePwElo { get; set; }

    public int Kudos { get; set; }

    public string PwMetal { get; set; }
    public string PwDropships { get; set; }
    public string PwBombers { get; set; }
    public string PwWarpcores { get; set; }
}