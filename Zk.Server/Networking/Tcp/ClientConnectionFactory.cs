using System.Net.Sockets;
using Microsoft.Extensions.Options;
using Zk.Server.Configuration;

namespace Zk.Server.Networking.Tcp;

/// <summary>
/// Captures restart-required framing settings and applies them to each accepted TCP connection.
/// </summary>
internal sealed class ClientConnectionFactory : IClientConnectionFactory
{
    private readonly int maxFrameLength;
    private readonly TimeSpan frameTimeout;
    private readonly IClientProtocol protocol;

    /// <summary>
    /// Creates a factory from the listener configuration validated during host startup.
    /// </summary>
    /// <param name="options">The configured TCP listener and framing settings.</param>
    /// <param name="protocol">The stable protocol facade used to create connection sessions.</param>
    public ClientConnectionFactory(
        IOptions<TcpServerOptions> options,
        IClientProtocol protocol)
    {
        ArgumentNullException.ThrowIfNull(options);
        ArgumentNullException.ThrowIfNull(protocol);

        TcpServerOptions configuredOptions = options.Value;
        maxFrameLength = configuredOptions.MaxFrameLength;
        frameTimeout = configuredOptions.FrameTimeout;
        this.protocol = protocol;
    }

    /// <inheritdoc />
    public ClientConnection Create(long connectionId, Socket socket)
    {
        return new ClientConnection(
            connectionId,
            socket,
            maxFrameLength,
            frameTimeout,
            protocol);
    }
}
