using System.Text.Json.Serialization;
using Zk.Server.Adapters.Chobby.Runtime;
using Zk.Server.Adapters.Chobby.Runtime.Messages;

namespace Zk.Server.Adapters.Chobby.Accounts;

/// <summary>
/// Represents the credential-bearing login payload emitted by the selected Chobby client.
/// </summary>
/// <remarks>
/// This is an inbound TCP adapter contract, not an account, session, or authentication request.
/// It is a class rather than a record so accidental string formatting cannot disclose its secret
/// fields. The adapter consumes it immediately and never retains or logs it.
/// </remarks>
[ProtocolCommand("Login")]
internal sealed class LoginClientMessage : IClientMessage
{
    /// <summary>
    /// Gets the client implementation version reported by Chobby.
    /// </summary>
    public required string LobbyVersion { get; init; }

    /// <summary>
    /// Gets the opaque installation identifier under Chobby's exact JSON field name.
    /// </summary>
    [JsonPropertyName("InstallID")]
    public required string InstallId { get; init; }

    /// <summary>
    /// Gets the requested account name without asserting that Neo has authenticated it.
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    /// Gets the Steam downloadable-content identifiers reported by Chobby.
    /// </summary>
    public required ulong[] Dlc { get; init; }

    /// <summary>
    /// Gets the opaque user fingerprint under Chobby's exact JSON field name.
    /// </summary>
    [JsonPropertyName("UserID")]
    public required string UserId { get; init; }

    /// <summary>
    /// Gets the client-calculated password hash when password login is used.
    /// </summary>
    public string? PasswordHash { get; init; }

    /// <summary>
    /// Gets the Steam authentication ticket when Steam login is used.
    /// </summary>
    public string? SteamAuthToken { get; init; }

    /// <summary>
    /// Gets the selected client's transport-level client kind.
    /// </summary>
    public int ClientType { get; init; }
}
