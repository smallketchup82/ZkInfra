using Zk.Server.Adapters.Chobby.Runtime;
using Zk.Server.Adapters.Chobby.Runtime.Dispatch;

namespace Zk.Server.Adapters.Chobby.Accounts;

/// <summary>
/// Enforces the selected Chobby Login shape before it reaches account application behaviour.
/// </summary>
/// <remarks>
/// These checks establish transport structure only. They do not verify credentials, create an
/// identity, authorize the connection, or retain any sensitive field.
/// </remarks>
internal sealed class LoginClientMessageValidator : IClientMessageValidator<LoginClientMessage>
{
    /// <inheritdoc />
    public bool IsValid(LoginClientMessage message)
    {
        ArgumentNullException.ThrowIfNull(message);

        return !string.IsNullOrWhiteSpace(message.LobbyVersion) &&
               !string.IsNullOrWhiteSpace(message.InstallId) &&
               !string.IsNullOrWhiteSpace(message.Name) &&
               !string.IsNullOrWhiteSpace(message.UserId) &&
               message.Dlc is not null &&
               message.ClientType == 1 &&
               (message.PasswordHash is null || !string.IsNullOrWhiteSpace(message.PasswordHash)) &&
               (message.SteamAuthToken is null || !string.IsNullOrWhiteSpace(message.SteamAuthToken));
    }
}
