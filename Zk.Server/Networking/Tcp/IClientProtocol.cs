namespace Zk.Server.Networking.Tcp;

/// <summary>
/// Creates a protocol session for each accepted framed TCP connection.
/// </summary>
/// <remarks>
/// The TCP transport depends only on this facade. Concrete protocol commands, serialization,
/// message adapters, and connection initialization remain owned by the selected-client module.
/// </remarks>
internal interface IClientProtocol
{
    /// <summary>
    /// Creates the protocol state bound to one connection and its absolute outbound frame limit.
    /// </summary>
    /// <param name="sender">The connection-owned bounded frame sender.</param>
    /// <param name="maxFrameLength">The largest frame content excluding its delimiter.</param>
    /// <returns>A session used for the complete lifetime of the connection.</returns>
    IClientProtocolSession CreateSession(
        IConnectionFrameSender sender,
        int maxFrameLength);
}
