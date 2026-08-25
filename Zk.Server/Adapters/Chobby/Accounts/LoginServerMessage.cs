using Zk.Server.Adapters.Chobby.Runtime;
using Zk.Server.Adapters.Chobby.Runtime.Messages;

namespace Zk.Server.Adapters.Chobby.Accounts;

/// <summary>
/// Reports the temporary sample outcome of a typed Chobby login exchange.
/// </summary>
/// <remarks>
/// The current response proves transport compatibility only. It does not create an authenticated
/// identity, issue a session token, or authorize subsequent commands.
/// </remarks>
[ProtocolCommand("LoginResponse")]
internal sealed record LoginServerMessage : IServerMessage
{
    /// <summary>
    /// Gets the client-requested name echoed for a coherent sample login presentation.
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    /// Gets the hardcoded sample result understood by the selected client.
    /// </summary>
    public LoginResultCode ResultCode { get; init; }
}

/// <summary>
/// Defines the result values that Neo has deliberately adopted for its current sample response.
/// </summary>
internal enum LoginResultCode
{
    /// <summary>
    /// Tells Chobby that the sample transport exchange succeeded.
    /// </summary>
    Ok = 0,
}
