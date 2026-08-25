using Zk.Server.Adapters.Chobby.Runtime.Messages;

namespace Zk.Server.Adapters.Chobby.Runtime.Dispatch;

/// <summary>
/// Applies transport-contract rules that cannot be expressed by typed JSON deserialization alone.
/// </summary>
/// <typeparam name="TMessage">The client wire contract whose structure is validated.</typeparam>
/// <remarks>
/// Validators are pure boundary checks. Authentication, authorization, persistence lookups, and
/// other application outcomes belong to the invoked application use case instead.
/// </remarks>
internal interface IClientMessageValidator<in TMessage>
    where TMessage : IClientMessage
{
    /// <summary>
    /// Determines whether the materialized message satisfies its adopted transport contract.
    /// </summary>
    /// <param name="message">The message produced by strict JSON deserialization.</param>
    /// <returns><see langword="true"/> when the message may enter its adapter.</returns>
    bool IsValid(TMessage message);
}
