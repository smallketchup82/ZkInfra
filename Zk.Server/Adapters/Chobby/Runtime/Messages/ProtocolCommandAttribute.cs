namespace Zk.Server.Adapters.Chobby.Runtime.Messages;

/// <summary>
/// Assigns the exact case-sensitive wire command used by a typed Chobby message.
/// </summary>
/// <remarks>
/// The attribute is inspected only during bounded startup discovery over explicitly supplied
/// Neo-owned types. Client input can select only an entry frozen into the validated catalog.
/// </remarks>
[AttributeUsage(AttributeTargets.Class, Inherited = false)]
internal sealed class ProtocolCommandAttribute(string command) : Attribute
{
    /// <summary>
    /// Gets the ASCII command written before or read from the JSON payload.
    /// </summary>
    public string Command { get; } = command;
}
