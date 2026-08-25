using System.Text;
using Zk.Server.Adapters.Chobby.Accounts;
using Zk.Server.Adapters.Chobby.Runtime;
using Zk.Server.Adapters.Chobby.Runtime.Connection;
using Zk.Server.Adapters.Chobby.Runtime.Dispatch;
using Zk.Server.Adapters.Chobby.Runtime.Wire;
using Zk.Server.Configuration;
using Zk.Server.Networking.Tcp;

namespace Zk.Server.Tests.Adapters.Chobby.Accounts;

/// <summary>
/// Verifies that the Login adapter receives a typed request and emits only the current sample
/// response through its stable connection context.
/// </summary>
[TestFixture]
public sealed class ChobbyAccountAdapterTests
{
    [Test]
    public async Task Typed_login_returns_minimal_success_for_requested_name()
    {
        var sender = new RecordingFrameSender();
        var context = createContext(sender);
        var adapter = new ChobbyAccountAdapter();

        await adapter.AdaptAsync(createValidMessage(), context, CancellationToken.None);

        Assert.That(sender.Frames, Has.Count.EqualTo(1));
        Assert.That(
            Encoding.UTF8.GetString(sender.Frames.Single()),
            Is.EqualTo("LoginResponse {\"Name\":\"test\",\"ResultCode\":0}\n"));
    }

    [Test]
    public void Cancellation_prevents_a_response()
    {
        var sender = new RecordingFrameSender();
        var context = createContext(sender);
        var adapter = new ChobbyAccountAdapter();

        Assert.That(
            async () => await adapter.AdaptAsync(
                createValidMessage(),
                context,
                new CancellationToken(canceled: true)),
            Throws.InstanceOf<OperationCanceledException>());
        Assert.That(sender.Frames, Is.Empty);
    }

    private static LoginClientMessage createValidMessage() =>
        new()
        {
            LobbyVersion = "Chobby",
            InstallId = "sample-install",
            Name = "test",
            Dlc = [842950, 842951, 842952],
            UserId = "sample-user",
            PasswordHash = "sample-hash",
            ClientType = 1,
        };

    private static ClientMessageContext createContext(RecordingFrameSender sender)
    {
        ChobbyProtocolCatalog catalog = ChobbyProtocolCatalog.Create(
            [typeof(LoginServerMessage)]);
        return new ClientMessageContext(
            sender,
            new ServerMessageSerializer(catalog),
            TcpServerOptions.DEFAULT_MAX_FRAME_LENGTH);
    }

    /// <summary>
    /// Captures serialized output without exposing a socket to the Login adapter.
    /// </summary>
    private sealed class RecordingFrameSender : IConnectionFrameSender
    {
        public long ConnectionId => 1;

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
}
