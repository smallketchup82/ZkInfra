namespace Zk.Server.Adapters.Chobby.Runtime.Connection;

/// <summary>
/// Owns Chobby-specific server-first output for a newly established protocol connection.
/// </summary>
/// <remarks>
/// Exactly one implementation is discovered at startup. The TCP listener and connection remain
/// unaware of the messages required to initialize the selected client.
/// </remarks>
internal interface IClientConnectionInitializer
{
    /// <summary>
    /// Produces the protocol initialization output before inbound frames are processed.
    /// </summary>
    /// <param name="context">The response context bound to the new connection.</param>
    /// <param name="cancellationToken">Cancels initialization when the connection ends.</param>
    /// <returns>A task that completes when initialization output has entered the bounded queue.</returns>
    ValueTask InitializeAsync(
        ClientMessageContext context,
        CancellationToken cancellationToken);
}
