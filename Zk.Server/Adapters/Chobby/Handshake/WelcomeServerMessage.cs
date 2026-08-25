using System.Text.Json.Serialization;
using Zk.Server.Adapters.Chobby.Runtime;
using Zk.Server.Adapters.Chobby.Runtime.Messages;

namespace Zk.Server.Adapters.Chobby.Handshake;

/// <summary>
/// Describes the server-first handshake that allows the selected Chobby client to begin login.
/// </summary>
/// <remarks>
/// Properties are init-only because an instance may wait in an asynchronous outbound queue. Values
/// not yet truthfully supplied by Neo remain null and are omitted from the wire payload.
/// </remarks>
[ProtocolCommand("Welcome")]
internal sealed record WelcomeServerMessage : IServerMessage
{
    /// <summary>
    /// Gets the suggested Spring engine version, or null when Neo has no recommendation.
    /// </summary>
    public string? Engine { get; init; }

    /// <summary>
    /// Gets the suggested Zero-K game version, or null when Neo has no recommendation.
    /// </summary>
    public string? Game { get; init; }

    /// <summary>
    /// Gets the number of authenticated users currently represented by Neo.
    /// </summary>
    public int UserCount { get; init; }

    /// <summary>
    /// Gets the server implementation version used by Chobby for protocol compatibility checks.
    /// </summary>
    public required string Version { get; init; }

    /// <summary>
    /// Gets the optional authentication challenge associated with the connection.
    /// </summary>
    public string? ChallengeToken { get; init; }

    /// <summary>
    /// Gets the optional server public key advertised under Chobby's expected JSON field name.
    /// </summary>
    [JsonPropertyName("ServerPubKey")]
    public string? ServerPublicKey { get; init; }

    /// <summary>
    /// Gets optional account names the client should suppress from presentation.
    /// </summary>
    public IReadOnlyList<string>? Blacklist { get; init; }

    /// <summary>
    /// Gets optional PlanetWars faction presentation data.
    /// </summary>
    public IReadOnlyList<WelcomeFaction>? Factions { get; init; }

    /// <summary>
    /// Gets whether the server is currently preventing additional users from logging in.
    /// </summary>
    public bool UserCountLimited { get; init; }
}

/// <summary>
/// Describes one optional faction entry embedded in a <see cref="WelcomeServerMessage"/> payload.
/// </summary>
internal sealed record WelcomeFaction
{
    /// <summary>
    /// Gets the faction's display name.
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    /// Gets the faction's compact identifier.
    /// </summary>
    public required string Shortcut { get; init; }

    /// <summary>
    /// Gets the faction's client-facing colour representation.
    /// </summary>
    public required string Color { get; init; }
}
