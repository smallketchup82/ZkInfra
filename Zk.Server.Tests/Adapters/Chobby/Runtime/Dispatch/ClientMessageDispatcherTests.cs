using System.Buffers;
using System.Text;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Zk.Server.Adapters.Chobby.Runtime;
using Zk.Server.Adapters.Chobby.Runtime.Composition;
using Zk.Server.Adapters.Chobby.Runtime.Connection;
using Zk.Server.Adapters.Chobby.Runtime.Dispatch;
using Zk.Server.Adapters.Chobby.Runtime.Wire;
using Zk.Server.Configuration;
using Zk.Server.Networking.Tcp;

namespace Zk.Server.Tests.Adapters.Chobby.Runtime;

/// <summary>
/// Verifies generic command lookup, strict materialization, scoped invocation, and privacy-safe
/// diagnostics independently from TCP framing.
/// </summary>
[TestFixture]
public sealed class ClientMessageDispatcherTests
{
    private const string VALID_LOGIN =
        "Login {\"LobbyVersion\":\"Chobby\",\"InstallID\":\"secret-install\"," +
        "\"Name\":\"test\",\"Dlc\":[842950,842951,842952]," +
        "\"UserID\":\"secret-user\",\"PasswordHash\":\"secret-hash\"," +
        "\"ClientType\":1}";

    [Test]
    public async Task Login_is_discovered_deserialized_validated_and_dispatched()
    {
        using var harness = new DispatchHarness();

        await harness.DispatchAsync(VALID_LOGIN);

        Assert.That(harness.Sender.Frames, Has.Count.EqualTo(1));
        Assert.That(
            Encoding.UTF8.GetString(harness.Sender.Frames.Single()),
            Is.EqualTo("LoginResponse {\"Name\":\"test\",\"ResultCode\":0}\n"));
    }

    [Test]
    public async Task Login_diagnostic_omits_sensitive_payload_fields()
    {
        using var harness = new DispatchHarness();

        await harness.DispatchAsync(VALID_LOGIN);

        string diagnostic = harness.Logger.Messages.Single();
        Assert.Multiple(() =>
        {
            Assert.That(diagnostic, Does.Contain("command Login"));
            Assert.That(diagnostic, Does.Not.Contain("test"));
            Assert.That(diagnostic, Does.Not.Contain("secret-install"));
            Assert.That(diagnostic, Does.Not.Contain("secret-user"));
            Assert.That(diagnostic, Does.Not.Contain("secret-hash"));
        });
    }

    [Test]
    public async Task Steam_ticket_login_is_materialized_without_a_password_hash()
    {
        const string steamLogin =
            "Login {\"LobbyVersion\":\"Chobby\",\"InstallID\":\"sample-install\"," +
            "\"Name\":\"test\",\"Dlc\":[],\"UserID\":\"sample-user\"," +
            "\"SteamAuthToken\":\"sample-ticket\",\"ClientType\":1}";
        using var harness = new DispatchHarness();

        await harness.DispatchAsync(steamLogin);

        Assert.That(harness.Sender.Frames, Has.Count.EqualTo(1));
    }

    [TestCase("Login {}")]
    [TestCase("Login {\"LobbyVersion\":\"Chobby\",\"InstallID\":\"i\",\"Dlc\":[],\"UserID\":\"u\",\"ClientType\":1}")]
    [TestCase("Login {\"LobbyVersion\":\"Chobby\",\"InstallID\":\"i\",\"Name\":\"test\",\"Dlc\":[],\"UserID\":1,\"ClientType\":1}")]
    [TestCase("Login {\"LobbyVersion\":\"Chobby\",\"InstallID\":\"i\",\"name\":\"test\",\"Dlc\":[],\"UserID\":\"u\",\"ClientType\":1}")]
    [TestCase("Login {\"LobbyVersion\":\"Chobby\",\"InstallID\":\"i\",\"Name\":\"test\",\"Dlc\":[],\"UserID\":\"u\",\"ClientType\":1,\"Unknown\":true}")]
    [TestCase("Login {\"LobbyVersion\":\"\",\"InstallID\":\"i\",\"Name\":\"test\",\"Dlc\":[],\"UserID\":\"u\",\"ClientType\":1}")]
    [TestCase("Login {\"LobbyVersion\":\"Chobby\",\"InstallID\":\"i\",\"Name\":\"test\",\"Dlc\":null,\"UserID\":\"u\",\"ClientType\":1}")]
    [TestCase("Login {\"LobbyVersion\":\"Chobby\",\"InstallID\":\"i\",\"Name\":\"test\",\"Dlc\":[],\"UserID\":\"u\",\"ClientType\":2}")]
    [TestCase("Login {\"LobbyVersion\":\"Chobby\",\"InstallID\":\"i\",\"Name\":\"test\",\"Dlc\":[],\"UserID\":\"u\",\"PasswordHash\":\"\",\"ClientType\":1}")]
    [TestCase("Login {\"LobbyVersion\":\"Chobby\",\"InstallID\":\"i\",\"Name\":\"test\",\"Dlc\":[],\"UserID\":\"u\",\"SteamAuthToken\":\" \",\"ClientType\":1}")]
    public void Invalid_login_is_rejected_before_its_adapter(string frame)
    {
        using var harness = new DispatchHarness();

        InvalidDataException exception = Assert.ThrowsAsync<InvalidDataException>(async () =>
            await harness.DispatchAsync(frame))!;

        Assert.Multiple(() =>
        {
            Assert.That(exception.Message, Is.EqualTo(
                "The Login payload does not match Neo's adopted client contract."));
            Assert.That(harness.Sender.Frames, Is.Empty);
        });
    }

    [Test]
    public async Task Structurally_valid_unknown_command_is_ignored_and_reported()
    {
        using var harness = new DispatchHarness();

        await harness.DispatchAsync("Unknown {}");

        Assert.Multiple(() =>
        {
            Assert.That(harness.Sender.Frames, Is.Empty);
            Assert.That(harness.Logger.Messages.Single(), Does.Contain("unsupported command Unknown"));
        });
    }

    [TestCase("Unknown []")]
    [TestCase("Unknown {not-json}")]
    [TestCase("Unknown {} {}")]
    public void Malformed_unknown_payload_is_rejected(string frame)
    {
        using var harness = new DispatchHarness();

        Assert.That(
            async () => await harness.DispatchAsync(frame),
            Throws.InstanceOf<InvalidDataException>());
        Assert.That(harness.Sender.Frames, Is.Empty);
    }

    /// <summary>
    /// Composes the production Chobby catalog and dispatcher with observable test boundaries.
    /// </summary>
    private sealed class DispatchHarness : IDisposable
    {
        private readonly ServiceProvider services;
        private readonly ClientMessageDispatcher dispatcher;
        private readonly ClientMessageContext context;

        public DispatchHarness()
        {
            var registrations = new ServiceCollection();
            registrations.AddLogging();
            registrations.AddChobbyProtocol(typeof(ChobbyProtocol).Assembly);
            Logger = new RecordingLogger<ClientMessageDispatcher>();
            registrations.AddSingleton<ILogger<ClientMessageDispatcher>>(Logger);
            services = registrations.BuildServiceProvider(validateScopes: true);
            dispatcher = services.GetRequiredService<ClientMessageDispatcher>();
            Sender = new RecordingFrameSender();
            context = new ClientMessageContext(
                Sender,
                services.GetRequiredService<ServerMessageSerializer>(),
                TcpServerOptions.DEFAULT_MAX_FRAME_LENGTH);
        }

        public RecordingFrameSender Sender { get; }

        public RecordingLogger<ClientMessageDispatcher> Logger { get; }

        public ValueTask DispatchAsync(string frame)
        {
            var bytes = new ReadOnlySequence<byte>(Encoding.UTF8.GetBytes(frame));
            return dispatcher.DispatchAsync(
                ClientMessageParser.Parse(bytes),
                context,
                CancellationToken.None);
        }

        public void Dispose() => services.Dispose();
    }

    /// <summary>
    /// Captures complete serialized response frames outside a network connection.
    /// </summary>
    private sealed class RecordingFrameSender : IConnectionFrameSender
    {
        public long ConnectionId => 17;

        public List<byte[]> Frames { get; } = [];

        public ValueTask SendFrameAsync(
            ReadOnlyMemory<byte> frame,
            CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            Frames.Add(frame.ToArray());
            return ValueTask.CompletedTask;
        }
    }

    /// <summary>
    /// Captures formatted dispatch events so tests can prove secret payload data is never logged.
    /// </summary>
    private sealed class RecordingLogger<T> : ILogger<T>
    {
        public List<string> Messages { get; } = [];

        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(
            LogLevel logLevel,
            EventId eventId,
            TState state,
            Exception? exception,
            Func<TState, Exception?, string> formatter)
        {
            Messages.Add(formatter(state, exception));
        }
    }
}
