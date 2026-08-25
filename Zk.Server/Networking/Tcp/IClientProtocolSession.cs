using System.Buffers;

namespace Zk.Server.Networking.Tcp;

/// <summary>
/// Owns protocol processing context for one framed TCP connection without owning its socket.
/// </summary>
/// <remarks>
/// Initialization runs once before client frames are processed. Frame processing is awaited in
/// arrival order, so the implementation must not retain pooled frame memory after returning.
/// </remarks>
internal interface IClientProtocolSession
{
    /// <summary>
    /// Produces any protocol-required server-first output for the new connection.
    /// </summary>
    /// <param name="cancellationToken">Cancels initialization when the connection ends.</param>
    /// <returns>A task that completes when initialization output has been accepted.</returns>
    ValueTask InitializeAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Processes one complete frame before the transport releases its pooled bytes.
    /// </summary>
    /// <param name="frame">The complete frame excluding its delimiter.</param>
    /// <param name="cancellationToken">Cancels processing when the connection ends.</param>
    /// <returns>A task that completes after the frame has been fully processed.</returns>
    ValueTask ProcessFrameAsync(
        ReadOnlySequence<byte> frame,
        CancellationToken cancellationToken);
}
