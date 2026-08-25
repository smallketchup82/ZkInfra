namespace Zk.Server.Networking.Tcp;

/// <summary>
/// Accepts complete serialized frames for bounded, ordered transmission by one TCP connection.
/// </summary>
/// <remarks>
/// Protocol adapters transfer ownership of frame memory to the connection and must not mutate it
/// after enqueueing. A successful send means the frame entered the bounded queue, not that the peer
/// received it.
/// </remarks>
internal interface IConnectionFrameSender
{
    /// <summary>
    /// Gets the process-local identifier used to correlate this connection without exposing its
    /// network endpoint.
    /// </summary>
    long ConnectionId { get; }

    /// <summary>
    /// Waits for bounded queue capacity and transfers one complete frame to the connection writer.
    /// </summary>
    /// <param name="frame">The complete frame, including protocol delimiters.</param>
    /// <param name="cancellationToken">Cancels only the wait for queue capacity.</param>
    /// <returns>A task that completes after the frame enters the connection queue.</returns>
    ValueTask SendFrameAsync(
        ReadOnlyMemory<byte> frame,
        CancellationToken cancellationToken = default);
}
