namespace Zk.Server.Adapters.Chobby.Runtime.Messages;

/// <summary>
/// Marks an immutable Chobby wire contract that can be serialized for a client connection.
/// </summary>
/// <remarks>
/// Implementations are adapter output models rather than application or domain results. The
/// protocol catalog owns their exact commands and JSON serialization metadata.
/// </remarks>
internal interface IServerMessage;
