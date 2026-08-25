#if DEBUG
using System.Text;
#endif
using Zk.Server.Adapters.Chobby.Runtime.Messages;
using Zk.Server.Adapters.Chobby.Runtime.Wire;
using Zk.Server.Networking.Tcp;

namespace Zk.Server.Adapters.Chobby.Runtime.Connection;

/// <summary>
/// Binds typed Chobby responses to one originating connection without exposing its socket.
/// </summary>
/// <remarks>
/// The context belongs to one protocol session. Sending serializes through the immutable protocol
/// catalog and then transfers the complete frame to the connection's bounded FIFO.
/// </remarks>
internal sealed class ClientMessageContext
{
    private readonly IConnectionFrameSender sender;
    private readonly ServerMessageSerializer serializer;
    private readonly int maxFrameLength;
#if DEBUG
    private readonly ILogger<ChobbyProtocol>? logger;
#endif

    public ClientMessageContext(
        IConnectionFrameSender sender,
        ServerMessageSerializer serializer,
        int maxFrameLength
#if DEBUG
        , ILogger<ChobbyProtocol>? logger = null
#endif
        )
    {
        ArgumentNullException.ThrowIfNull(sender);
        ArgumentNullException.ThrowIfNull(serializer);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maxFrameLength);

        this.sender = sender;
        this.serializer = serializer;
        this.maxFrameLength = maxFrameLength;
#if DEBUG
        this.logger = logger;
#endif
    }

    /// <summary>
    /// Gets the process-local connection identifier used for privacy-safe diagnostics.
    /// </summary>
    public long ConnectionId => sender.ConnectionId;

    /// <summary>
    /// Serializes and enqueues one typed response for ordered transmission to this client.
    /// </summary>
    /// <param name="message">The immutable server wire contract to send.</param>
    /// <param name="cancellationToken">Cancels only serialization-adjacent queue waiting.</param>
    /// <returns>A task that completes when the serialized frame enters the connection queue.</returns>
    public ValueTask SendAsync(
        IServerMessage message,
        CancellationToken cancellationToken = default)
    {
        byte[] frame = serializer.Serialize(message, maxFrameLength);
#if DEBUG
        // Development-only wire inspection may expose future sensitive server payloads.
        // Keep this block compile-time excluded from Release builds.
        logger?.LogDebug(
            new EventId(1112, "RawServerFrameSent"),
            "Connection {ConnectionId} sending raw frame: {RawFrame}",
            ConnectionId,
            string.Concat(Encoding.UTF8.GetString(frame.AsSpan(0, frame.Length - 1)), "\\n"));
#endif
        return sender.SendFrameAsync(frame, cancellationToken);
    }
}
