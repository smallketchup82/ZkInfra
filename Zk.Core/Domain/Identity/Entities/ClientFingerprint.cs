using Zk.Core.Domain.Common;

namespace Zk.Core.Domain.Identity.Entities;

public sealed class ClientFingerprint : Entity<Guid>
{
    public AccountId AccountId { get; private set; } = null!;
    public string IpAddress { get; private set; } = string.Empty;
    public long UserId { get; private set; }
    public string InstallId { get; private set; } = string.Empty;

    public int LoginCount { get; private set; }
    public DateTime FirstSeen { get; private set; }
    public DateTime LastSeen { get; private set; }

    public ClientFingerprint(Guid id, AccountId accountId, string ipAddress, long userId, string installId) : base(id)
    {
        AccountId = accountId ?? throw new ArgumentNullException(nameof(accountId));

        if (string.IsNullOrWhiteSpace(ipAddress))
            throw new ArgumentException("IP address cannot be empty.", nameof(ipAddress));
        if (ipAddress.Length > 50)
            throw new ArgumentException("IP address cannot exceed 50 characters.", nameof(ipAddress));

        IpAddress = ipAddress;
        UserId = userId;

        installId ??= string.Empty;
        if (installId.Length > 50)
            throw new ArgumentException("Install ID cannot exceed 50 characters.", nameof(installId));

        InstallId = installId;
        FirstSeen = DateTime.UtcNow;
        LastSeen = DateTime.UtcNow;
        LoginCount = 1;
    }

    public void RecordLogin()
    {
        LoginCount++;
        LastSeen = DateTime.UtcNow;
    }

    private ClientFingerprint() {}
}