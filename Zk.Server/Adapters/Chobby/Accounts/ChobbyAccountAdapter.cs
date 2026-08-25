using Zk.Server.Adapters.Chobby.Runtime;
using Zk.Server.Adapters.Chobby.Runtime.Connection;
using Zk.Server.Adapters.Chobby.Runtime.Dispatch;

namespace Zk.Server.Adapters.Chobby.Accounts;

/// <summary>
/// Adapts one typed selected-client Login request into the temporary sample response.
/// </summary>
/// <remarks>
/// The adapter is resolved in one message scope so a future account application use case can use
/// scoped dependencies. Credential verification, identity ownership, persistence, authorization,
/// and session creation are outside this sample-response slice.
/// </remarks>
internal sealed class ChobbyAccountAdapter : IClientMessageAdapter<LoginClientMessage>
{
    /// <summary>
    /// Enqueues one minimal response without treating the requested identity as authenticated.
    /// </summary>
    /// <param name="message">The deserialized and structurally validated Login contract.</param>
    /// <param name="context">The ordered response context bound to the originating connection.</param>
    /// <param name="cancellationToken">Cancels bounded-queue waiting with the connection.</param>
    /// <returns>A task that completes after the response enters the connection's outbound queue.</returns>
    public ValueTask AdaptAsync(
        LoginClientMessage message,
        ClientMessageContext context,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(message);
        ArgumentNullException.ThrowIfNull(context);
        cancellationToken.ThrowIfCancellationRequested();

        return context.SendAsync(
            new LoginServerMessage
            {
                Name = message.Name,
                ResultCode = LoginResultCode.Ok,
            },
            cancellationToken);
    }
}
