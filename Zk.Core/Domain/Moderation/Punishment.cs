using Zk.Core.Domain.Common;
using Zk.Core.Domain.Identity;

namespace Zk.Core.Domain.Moderation;

public sealed class Punishment : Entity<Guid>
{
    public AccountId TargetAccountId { get; private set; }
    public AccountId? CreatedAccountId { get; private set; }

    // Context
    public string Reason { get; private set; } = String.Empty;
    public DateTime TimeIssued { get; private set; }
    public DateTime? BanExpires { get; private set; }

    // Infrastructure
    public bool BanMute { get; private set; }
    public bool BanVotes { get; private set; }
    public bool BanCommanders { get; private set; }
    public bool BanUnlocks { get; private set; }
    public bool BanSite { get; private set; }
    public bool BanLobby { get; private set; }
    public bool BanSpecChat { get; private set; }
    public bool BanForum { get; private set; }

    // Fingerprint bans
    public string? BanIp { get; private set; }
    public long? HardwareUserId { get; private set; }
    public string? InstallId { get; private set; }

    // Administrative options
    public bool DeleteInfluence { get; private set; }
    public bool DeleteXp { get; private set; }
    public bool SegregateHost { get; private set; }
    public bool MessageOnly { get; private set; }

    private int PunishmentId { get; set; }

    private Punishment() {}
}