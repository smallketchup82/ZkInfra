using System.Text;
using Zk.Server.Adapters.Chobby.Accounts;
using Zk.Server.Adapters.Chobby.Handshake;
using Zk.Server.Adapters.Chobby.Runtime;
using Zk.Server.Adapters.Chobby.Runtime.Dispatch;
using Zk.Server.Adapters.Chobby.Runtime.Messages;
using Zk.Server.Adapters.Chobby.Runtime.Wire;
using Zk.Server.Configuration;

namespace Zk.Server.Tests.Adapters.Chobby.Runtime;

/// <summary>
/// Verifies exact, bounded server-message serialization through a DI-owned immutable catalog.
/// </summary>
[TestFixture]
public sealed class ServerMessageSerializerTests
{
    [Test]
    public void Minimal_welcome_matches_selected_client_wire_contract()
    {
        var serializer = createSerializer(typeof(WelcomeServerMessage));
        var message = new WelcomeServerMessage
        {
            UserCount = 0,
            Version = "Neo",
            UserCountLimited = false,
        };

        byte[] frame = serializer.Serialize(
            message,
            TcpServerOptions.DEFAULT_MAX_FRAME_LENGTH);

        Assert.That(
            Encoding.UTF8.GetString(frame),
            Is.EqualTo(
                "Welcome {\"UserCount\":0,\"Version\":\"Neo\",\"UserCountLimited\":false}\n"));
    }

    [Test]
    public void Optional_welcome_fields_use_expected_names_and_escape_values()
    {
        var serializer = createSerializer(typeof(WelcomeServerMessage));
        var message = new WelcomeServerMessage
        {
            Engine = "engine\"name",
            Game = "game",
            UserCount = 1,
            Version = "version",
            ChallengeToken = "challenge",
            ServerPublicKey = "public-key",
            Blacklist = ["Blocked"],
            Factions =
            [
                new WelcomeFaction
                {
                    Name = "Faction",
                    Shortcut = "F",
                    Color = "#ffffff",
                },
            ],
            UserCountLimited = true,
        };

        byte[] frame = serializer.Serialize(
            message,
            TcpServerOptions.DEFAULT_MAX_FRAME_LENGTH);

        Assert.That(
            Encoding.UTF8.GetString(frame),
            Is.EqualTo(
                "Welcome {\"Engine\":\"engine\\u0022name\",\"Game\":\"game\"," +
                "\"UserCount\":1,\"Version\":\"version\",\"ChallengeToken\":\"challenge\"," +
                "\"ServerPubKey\":\"public-key\",\"Blacklist\":[\"Blocked\"]," +
                "\"Factions\":[{\"Name\":\"Faction\",\"Shortcut\":\"F\"," +
                "\"Color\":\"#ffffff\"}],\"UserCountLimited\":true}\n"));
    }

    [Test]
    public void Minimal_login_response_matches_selected_client_wire_contract()
    {
        var serializer = createSerializer(typeof(LoginServerMessage));
        var message = new LoginServerMessage
        {
            Name = "test",
            ResultCode = LoginResultCode.Ok,
        };

        byte[] frame = serializer.Serialize(
            message,
            TcpServerOptions.DEFAULT_MAX_FRAME_LENGTH);

        Assert.That(
            Encoding.UTF8.GetString(frame),
            Is.EqualTo("LoginResponse {\"Name\":\"test\",\"ResultCode\":0}\n"));
    }

    [Test]
    public void Outbound_frame_above_limit_is_rejected()
    {
        var serializer = createSerializer(typeof(WelcomeServerMessage));
        var message = new WelcomeServerMessage
        {
            UserCount = 0,
            Version = new string('a', TcpServerOptions.DEFAULT_MAX_FRAME_LENGTH),
        };

        InvalidDataException exception = Assert.Throws<InvalidDataException>(() =>
            serializer.Serialize(message, TcpServerOptions.DEFAULT_MAX_FRAME_LENGTH))!;

        Assert.That(exception.Message, Does.Contain("Outbound frame length"));
    }

    [Test]
    public void Catalog_discovered_message_serializes_without_a_switch()
    {
        var serializer = createSerializer(typeof(ExampleServerMessage));

        byte[] frame = serializer.Serialize(
            new ExampleServerMessage { Value = "discovered" },
            TcpServerOptions.DEFAULT_MAX_FRAME_LENGTH);

        Assert.That(
            Encoding.UTF8.GetString(frame),
            Is.EqualTo("Example {\"Value\":\"discovered\"}\n"));
    }

    [Test]
    public void Undiscovered_message_type_is_rejected()
    {
        var serializer = createSerializer(typeof(ExampleServerMessage));

        NotSupportedException exception = Assert.Throws<NotSupportedException>(() =>
            serializer.Serialize(
                new UndiscoveredServerMessage(),
                TcpServerOptions.DEFAULT_MAX_FRAME_LENGTH))!;

        Assert.That(exception.Message, Does.Contain(nameof(UndiscoveredServerMessage)));
    }

    private static ServerMessageSerializer createSerializer(params Type[] messageTypes) =>
        new(ChobbyProtocolCatalog.Create(messageTypes));

    /// <summary>
    /// Proves that an attributed server contract needs no serializer switch or global cache.
    /// </summary>
    [ProtocolCommand("Example")]
    private sealed record ExampleServerMessage : IServerMessage
    {
        public required string Value { get; init; }
    }

    /// <summary>
    /// Exercises rejection of a concrete response absent from the catalog's bounded type set.
    /// </summary>
    [ProtocolCommand("Undiscovered")]
    private sealed record UndiscoveredServerMessage : IServerMessage;
}
