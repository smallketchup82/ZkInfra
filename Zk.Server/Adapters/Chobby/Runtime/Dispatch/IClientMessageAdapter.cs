using Zk.Server.Adapters.Chobby.Runtime.Connection;
using Zk.Server.Adapters.Chobby.Runtime.Messages;

namespace Zk.Server.Adapters.Chobby.Runtime.Dispatch;

/// <summary>
/// Adapts one typed Chobby request into application work and client-facing output.
/// </summary>
/// <typeparam name="TMessage">The client wire contract explicitly handled by this adapter.</typeparam>
/// <remarks>
/// Implementations receive materialized, structurally validated messages. They must not parse JSON
/// or access sockets, and application or domain code must not implement this transport contract.
/// One cohesive adapter may implement this interface for multiple message types.
/// </remarks>
internal interface IClientMessageAdapter<in TMessage>
    where TMessage : IClientMessage
{
    /// <summary>
    /// Processes one typed message within the short dependency-injection scope created for it.
    /// </summary>
    /// <param name="message">The deserialized and structurally validated wire message.</param>
    /// <param name="context">The response context bound to the originating connection.</param>
    /// <param name="cancellationToken">Cancels application work and response queue waiting.</param>
    /// <returns>A task that completes after all synchronous request processing is finished.</returns>
    ValueTask AdaptAsync(
        TMessage message,
        ClientMessageContext context,
        CancellationToken cancellationToken);
}
