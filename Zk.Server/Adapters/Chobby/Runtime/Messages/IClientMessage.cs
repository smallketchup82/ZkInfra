namespace Zk.Server.Adapters.Chobby.Runtime.Messages;

/// <summary>
/// Marks a typed Chobby wire contract that can be received from a client connection.
/// </summary>
/// <remarks>
/// Implementations contain untrusted transport data only. They are not application requests,
/// domain entities, or owners of dispatch and business behaviour.
/// </remarks>
internal interface IClientMessage;
