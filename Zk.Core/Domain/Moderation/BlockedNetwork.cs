using Zk.Core.Domain.Common;

namespace Zk.Core.Domain.Moderation;

public enum NetworkBlockType
{
    IpRange = 0,
    Hostname = 1,
    Company = 2
}

public sealed class BlockedNetwork : Entity<Guid>
{
    /// <summary>
    /// An identifier for the blocked network.
    /// Can be an IP range (e.g., "192.168.1.0/24"), Hosts (e.g., "example.com"), or Company name (e.g., "Example Corp").
    /// </summary>
    public string Identifier { get; private set; } = string.Empty;

    /// <summary>
    /// The type of block to perform.
    /// </summary>
    public NetworkBlockType BlockType { get; private set; }

    public string? Comment { get; private set; }

    private BlockedNetwork() { }
}