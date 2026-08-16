using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;
using Zk.Core.Domain.Common;
using Zk.Core.Domain.Identity;
using Zk.Core.Domain.PlanetWars;
using Zk.Core.Domain.Social.Factions;

namespace Zk.Core.Domain.Social.Clans;

public class Clan : Entity<Guid>, IValidatableObject
{
    private int ClanID { get; set; }

    public string ClanName { get; private set; }
    public string Description { get; private set; }
    public string Password { get; private set; }
    public string SecretTopic { get; private set; }
    public string Shortcut { get; private set; }
    public Guid? ForumThreadId { get; private set; }
    public bool IsDeleted { get; private set; }
    public Guid? FactionId { get; private set; }

    public Clan(Guid id, string clanName, string description, string password, string secretTopic, string shortcut, Guid? forumThreadId, bool isDeleted, Guid? factionId) : base(id)
    {
        ClanName = clanName;
        Description = description;
        Password = password;
        SecretTopic = secretTopic;
        Shortcut = shortcut;
        ForumThreadId = forumThreadId;
        IsDeleted = isDeleted;
        FactionId = factionId;
    }

    private Clan() { } // For EF Core

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (!IsShortcutValid(Shortcut))
            yield return new ValidationResult(
                "Invalid shortcut - can only contain numbers and letters and must be at least one character long",
                new[] { nameof(Shortcut) });
    }

    public bool CanJoin(Account account, int clanAccountsCount)
    {
        if (account == null) return true;
        if (account.ClanId != null) return false;
        if (account.FactionId != null && account.FactionId != FactionId) return false;
        if (PlanetWarsConsts.MAX_CLAN_SKILLED_SIZE.HasValue && clanAccountsCount >= PlanetWarsConsts.MAX_CLAN_SKILLED_SIZE) return false;
        return true;
    }

    public static bool IsShortcutValid(string text)
    {
        return Regex.IsMatch(text, "^[a-zA-Z0-9]{1,8}$");
    }

    public string GetImageUrl() => string.Format("/img/clans/{0}.png", Shortcut);
    public string GetBGImageUrl() => string.Format("/img/clans/{0}_bg.png", Shortcut);

    public static string ClanColor(Clan clan, Faction? faction)
    {
        if (clan == null || faction == null) return "";
        return faction.Color;
    }

    public override string ToString() => ClanName;

    public string GetClanChannel() => GetClanChannel(Shortcut);
    public static string GetClanChannel(string clanShortcut) => "clan_" + clanShortcut;
}