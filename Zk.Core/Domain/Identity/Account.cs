using Zk.Core.Domain.Common;
using Zk.Core.Domain.Identity.Entities;
using Zk.Core.Domain.Identity.ValueObjects;
using Zk.Core.Enums;

namespace Zk.Core.Domain.Identity;

public sealed class Account : Entity<AccountId>
{
    // Identity
    public string Name { get; private set; } = string.Empty;
    public string[]? Aliases { get; private set; }
    public string Email { get; private set; } = string.Empty;
    public string Country { get; private set; } = "??";

    public string? SteamId { get; private set; }
    public string? SteamName { get; private set; }

    public DevLevel DevLevel { get; private set; }
    public AdminLevel AdminLevel { get; private set; }

    public bool IsTourneyController { get; private set; }
    public bool IsBot { get; private set; }
    public string? SpecialNote { get; private set; }

    public int? ClanId { get; private set; }
    public Guid? FactionId { get; private set; }

    // Progression & State
    public int Xp { get; private set; }
    public int Level { get; private set; }
    public int Rank { get; private set; }
    public string? LobbyVersion { get; private set; }

    // Auth
    public PasswordHash Credentials { get; private set; } = null!;

    // Settings
    public bool CanPlayMultiplayer { get; private set; } = true;
    public bool IsDeleted { get; private set; }
    public bool HideCountry { get; private set; }
    public bool HasVpnException { get; private set; }

    // TODO: Move to Community/Forums
    public int ForumTotalUpvotes { get; private set; }
    public int ForumTotalDownvotes { get; private set; }
    public int? VotesAvailable { get; private set; }

    public bool HasKudos { get; private set; } // TODO: Move to Progression/Unlocks

    public int Cpu { get; private set; }
    public string? PurchasedDlc { get; private set; }

    public AccountActivity Activity { get; private set; } = null!;
    public Avatar? Avatar { get; private set; }

    private readonly List<ClientFingerprint> fingerprints = new();
    public IReadOnlyCollection<ClientFingerprint> Fingerprints => fingerprints.AsReadOnly();

    private readonly List<AccountRelation> relations = new();
    public IReadOnlyCollection<AccountRelation> Relations => relations.AsReadOnly();

    public Account(AccountId id, string name, string email, PasswordHash credentials) : base(id)
    {
        Credentials = credentials ?? throw new ArgumentNullException(nameof(credentials));
        UpdateName(name);
        UpdateEmail(email);
        Activity = AccountActivity.CreateNew();
    }

    private Account() { }

    public static bool IsValidLobbyName(string name)
    {
        if (string.IsNullOrEmpty(name) || name.Length > GlobalConst.MAX_USERNAME_LENGTH)
            return false;

        return name.All(c =>
            (c >= 'a' && c <= 'z') ||
            (c >= 'A' && c <= 'Z') ||
            (c >= '0' && c <= '9') ||
            c == '_' || c == '[' || c == ']');
    }

    public void UpdateName(string newName)
    {
        if (!IsValidLobbyName(newName))
            throw new ArgumentException("Invalid lobby name.", nameof(newName));

        if (!string.IsNullOrEmpty(Name) && Name != newName)
        {
            var aliasList = Aliases != null ? new List<string>(Aliases) : new List<string>();
            if (!aliasList.Contains(Name))
            {
                aliasList.Add(Name);
            }
            Aliases = aliasList.ToArray();
        }
        Name = newName;
    }

    public void UpdateEmail(string newEmail)
    {
        if (string.IsNullOrWhiteSpace(newEmail))
            throw new ArgumentException("Email cannot be empty.", nameof(newEmail));
        if (newEmail.Length > 200)
            throw new ArgumentException("Email cannot exceed 200 characters.", nameof(newEmail));
        if (!newEmail.Contains('@'))
            throw new ArgumentException("Invalid email format.", nameof(newEmail));

        Email = newEmail;
    }

    public void UpdateCountry(string countryCode)
    {
        if (string.IsNullOrWhiteSpace(countryCode))
            throw new ArgumentException("Country cannot be empty.", nameof(countryCode));
        if (countryCode.Length > 5)
            throw new ArgumentException("Country code cannot exceed 5 characters.", nameof(countryCode));

        Country = countryCode;
    }

    public void LinkSteam(string steamId, string steamName)
    {
        if (string.IsNullOrWhiteSpace(steamId))
            throw new ArgumentException("Steam ID cannot be empty.", nameof(steamId));
        if (string.IsNullOrWhiteSpace(steamName))
            throw new ArgumentException("Steam name cannot be empty.", nameof(steamName));
        if (steamName.Length > 200)
            throw new ArgumentException("Steam name cannot exceed 200 characters.", nameof(steamName));

        SteamId = steamId;
        SteamName = steamName;
    }

    public void SetDevLevel(DevLevel devLevel)
    {
        DevLevel = devLevel;
    }

    public void SetAdminLevel(AdminLevel adminLevel)
    {
        AdminLevel = adminLevel;
    }

    public void SetTourneyController(bool isTourneyController)
    {
        IsTourneyController = isTourneyController;
    }

    public void SetBot(bool isBot)
    {
        IsBot = isBot;
    }

    public void SetSpecialNote(string? specialNote)
    {
        if (specialNote != null && specialNote.Length > 200)
            throw new ArgumentException("Special note cannot exceed 200 characters.", nameof(specialNote));
        SpecialNote = specialNote;
    }

    public void JoinClan(int clanId)
    {
        ClanId = clanId;
    }

    public void LeaveClan()
    {
        ClanId = null;
    }

    public void JoinFaction(Guid factionId)
    {
        FactionId = factionId;
    }

    public void LeaveFaction()
    {
        FactionId = null;
    }

    public void AddXp(int xpToAdd)
    {
        if (xpToAdd < 0)
            throw new ArgumentException("XP to add cannot be negative.", nameof(xpToAdd));

        Xp += xpToAdd;
        CheckLevelUp();
    }

    private void CheckLevelUp()
    {
        while (Xp > GetXpForLevel(Level + 1))
        {
            Level++;
        }
    }

    public double GetLevelUpRatio()
    {
        int currentLevelXp = GetXpForLevel(Level);
        int nextLevelXp = GetXpForLevel(Level + 1);
        if (nextLevelXp == currentLevelXp) return 0.0;
        return (Xp - currentLevelXp) / (double)(nextLevelXp - currentLevelXp);
    }

    public static int GetXpForLevel(int level)
    {
        if (level < 0) return 0;
        return level * 80 + 20 * level * level;
    }

    public void UpdateRank(int rank)
    {
        if (rank < 0)
            throw new ArgumentException("Rank cannot be negative.", nameof(rank));
        Rank = rank;
    }

    public void UpdateLobbyVersion(string? lobbyVersion)
    {
        if (lobbyVersion != null && lobbyVersion.Length > 200)
            throw new ArgumentException("Lobby version cannot exceed 200 characters.", nameof(lobbyVersion));
        LobbyVersion = lobbyVersion;
    }

    public void SetCanPlayMultiplayer(bool canPlayMultiplayer)
    {
        CanPlayMultiplayer = canPlayMultiplayer;
    }

    public void MarkAsDeleted()
    {
        IsDeleted = true;
    }

    public void RestoreDeleted()
    {
        IsDeleted = false;
    }

    public void SetHideCountry(bool hideCountry)
    {
        HideCountry = hideCountry;
    }

    public void SetVpnException(bool hasVpnException)
    {
        HasVpnException = hasVpnException;
    }

    public void UpdateForumVotes(int forumTotalUpvotes, int forumTotalDownvotes, int? votesAvailable)
    {
        ForumTotalUpvotes = forumTotalUpvotes;
        ForumTotalDownvotes = forumTotalDownvotes;
        VotesAvailable = votesAvailable;
    }

    public void SetHasKudos(bool hasKudos)
    {
        HasKudos = hasKudos;
    }

    public void UpdateCpu(int cpu)
    {
        Cpu = cpu;
    }

    public void AddPurchasedDlc(ulong dlcId)
    {
        List<ulong> dlcList = [];
        if (!string.IsNullOrEmpty(PurchasedDlc))
        {
            dlcList = PurchasedDlc.Split(',').Select(ulong.Parse).ToList();
        }

        if (!dlcList.Contains(dlcId))
        {
            dlcList.Add(dlcId);
            PurchasedDlc = string.Join(",", dlcList);
        }
    }

    public void SetAvatar(Avatar? avatar)
    {
        Avatar = avatar;
    }

    public void UpdateActivity(AccountActivity activity)
    {
        Activity = activity ?? throw new ArgumentNullException(nameof(activity));
    }

    public bool VerifyPassword(string lobbyHashedPassword)
    {
        return Credentials.Verify(lobbyHashedPassword);
    }

    public bool VerifyPlainPassword(string plainPassword)
    {
        string lobbyHashed = PasswordHash.HashLobbyPassword(plainPassword);
        return VerifyPassword(lobbyHashed);
    }

    public bool CanEditWiki() => Level >= GlobalConst.WIKI_EDIT_LEVEL;

    public void RegisterLogin(string ipAddress, long userId, string installId)
    {
        if (string.IsNullOrWhiteSpace(ipAddress))
            throw new ArgumentException("IP address cannot be empty.", nameof(ipAddress));

        var existing = fingerprints.FirstOrDefault(f =>
            f.IpAddress == ipAddress &&
            f.UserId == userId &&
            f.InstallId == installId);

        if (existing != null)
        {
            existing.RecordLogin();
        }
        else
        {
            var fingerprint = new ClientFingerprint(Guid.NewGuid(), Id, ipAddress, userId, installId);
            fingerprints.Add(fingerprint);
        }

        Activity = Activity.RecordLogin();
    }

    public void SetRelation(AccountId targetAccountId, Relation relationType)
    {
        if (targetAccountId == null) throw new ArgumentNullException(nameof(targetAccountId));
        if (targetAccountId == Id) throw new ArgumentException("An account cannot have a relation with itself.");

        var existing = relations.FirstOrDefault(r => r.TargetAccountId == targetAccountId);
        if (existing != null)
        {
            if (relationType == Relation.None)
            {
                relations.Remove(existing);
            }
            else
            {
                existing.UpdateRelation(relationType);
            }
        }
        else if (relationType != Relation.None)
        {
            var newRelation = new AccountRelation(Guid.NewGuid(), Id, targetAccountId, relationType);
            relations.Add(newRelation);
        }
    }
}