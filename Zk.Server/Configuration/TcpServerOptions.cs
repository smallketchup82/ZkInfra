namespace Zk.Server.Configuration;

/// <summary>
/// Defines the restart-required deployment settings for Neo's TCP listener and connection framing.
/// </summary>
/// <remarks>
/// Values are bound from the <c>TcpServer</c> configuration section. Code-owned constants remain
/// upper safety ceilings so deployment configuration can reduce resource limits but cannot silently
/// remove the transport's bounded-resource guarantees.
/// </remarks>
internal sealed class TcpServerOptions
{
    internal const string SECTION_NAME = "TcpServer";
    internal const int DEFAULT_MAX_FRAME_LENGTH = 64 * 1024;
    internal const int ABSOLUTE_MAX_FRAME_LENGTH = 64 * 1024;
    internal const int ABSOLUTE_MAX_CONCURRENT_CLIENTS = 4096;
    internal const int ABSOLUTE_MAX_BACKLOG = 65_535;
    internal static readonly TimeSpan ABSOLUTE_MAX_FRAME_TIMEOUT = TimeSpan.FromMinutes(10);

    /// <summary>
    /// Gets or sets the IPv4 or IPv6 address on which the listener binds.
    /// </summary>
    public string Address { get; set; } = "127.0.0.1";

    /// <summary>
    /// Gets or sets the TCP port on which the listener binds.
    /// </summary>
    public int Port { get; set; } = 8200;

    /// <summary>
    /// Gets or sets the maximum number of pending connections retained by the operating system.
    /// </summary>
    public int Backlog { get; set; } = 512;

    /// <summary>
    /// Gets or sets the maximum number of connections Neo processes concurrently.
    /// </summary>
    public int MaxConcurrentClients { get; set; } = 256;

    /// <summary>
    /// Gets or sets the largest accepted newline-delimited frame, excluding its delimiter.
    /// </summary>
    public int MaxFrameLength { get; set; } = DEFAULT_MAX_FRAME_LENGTH;

    /// <summary>
    /// Gets or sets how long a connection may go without completing and processing a frame.
    /// </summary>
    public TimeSpan FrameTimeout { get; set; } = TimeSpan.FromMinutes(2);
}
