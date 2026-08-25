using Zk.Server.Adapters.Chobby.Runtime;
using Zk.Server.Adapters.Chobby.Runtime.Connection;

namespace Zk.Server.Adapters.Chobby.Handshake;

/// <summary>
/// Produces the minimal server-first Welcome required by the selected Chobby revision.
/// </summary>
/// <remarks>
/// The initializer owns only current handshake presentation. Authenticated user counts, version
/// policy, challenges, and other future data require their own demonstrated application inputs.
/// </remarks>
internal sealed class WelcomeConnectionInitializer : IClientConnectionInitializer
{
    /// <inheritdoc />
    public ValueTask InitializeAsync(
        ClientMessageContext context,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);

        return context.SendAsync(
            new WelcomeServerMessage
            {
                UserCount = 0,
                Version = "Neo",
                UserCountLimited = false,
            },
            cancellationToken);
    }
}
