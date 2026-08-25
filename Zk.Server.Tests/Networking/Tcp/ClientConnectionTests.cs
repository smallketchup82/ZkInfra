using System.Buffers;
using System.Net;
using System.Net.Sockets;
using Zk.Server.Configuration;
using Zk.Server.Networking.Tcp;

namespace Zk.Server.Tests.Networking.Tcp;

/// <summary>
/// Exercises one connection's framing, outbound ordering, bounds, deadlines, and lifecycle through
/// real loopback sockets without giving the transport knowledge of a concrete client protocol.
/// </summary>
[TestFixture]
public sealed class ClientConnectionTests
{
    private static readonly TimeSpan test_timeout = TimeSpan.FromSeconds(5);

    [Test]
    public async Task Complete_frame_is_forwarded_without_transport_interpretation()
    {
        (Socket serverSocket, Socket clientSocket) = await createConnectedSocketsAsync();
        var protocol = new RecordingProtocol();
        using (clientSocket)
        using (ClientConnection connection = createConnection(1, serverSocket, protocol))
        await using (var clientStream = new NetworkStream(clientSocket, ownsSocket: false))
        {
            Task connectionTask = connection.RunAsync(CancellationToken.None);

            await clientStream.WriteAsync("Unknown {}\n"u8.ToArray());
            clientSocket.Shutdown(SocketShutdown.Send);
            await connectionTask.WaitAsync(test_timeout);

            Assert.That(protocol.Frames, Has.Count.EqualTo(1));
            Assert.That(protocol.Frames[0], Is.EqualTo("Unknown {}"u8.ToArray()));
            Assert.That(clientSocket.Available, Is.Zero);
        }
    }

    [Test]
    public async Task Frame_can_arrive_across_multiple_tcp_reads()
    {
        (Socket serverSocket, Socket clientSocket) = await createConnectedSocketsAsync();
        var protocol = new RecordingProtocol();
        using (clientSocket)
        using (ClientConnection connection = createConnection(2, serverSocket, protocol))
        await using (var clientStream = new NetworkStream(clientSocket, ownsSocket: false))
        {
            Task connectionTask = connection.RunAsync(CancellationToken.None);

            await clientStream.WriteAsync("Te"u8.ToArray());
            await clientStream.WriteAsync("st {}\n"u8.ToArray());
            clientSocket.Shutdown(SocketShutdown.Send);
            await connectionTask.WaitAsync(test_timeout);

            Assert.That(protocol.Frames.Single(), Is.EqualTo("Test {}"u8.ToArray()));
        }
    }

    [Test]
    public async Task Multiple_frames_in_one_tcp_write_are_forwarded_in_order()
    {
        (Socket serverSocket, Socket clientSocket) = await createConnectedSocketsAsync();
        var protocol = new RecordingProtocol();
        using (clientSocket)
        using (ClientConnection connection = createConnection(3, serverSocket, protocol))
        await using (var clientStream = new NetworkStream(clientSocket, ownsSocket: false))
        {
            Task connectionTask = connection.RunAsync(CancellationToken.None);

            await clientStream.WriteAsync("One {}\nTwo {}\nThree {}\n"u8.ToArray());
            clientSocket.Shutdown(SocketShutdown.Send);
            await connectionTask.WaitAsync(test_timeout);

            Assert.That(
                protocol.Frames.Select(System.Text.Encoding.UTF8.GetString),
                Is.EqualTo(new[] { "One {}", "Two {}", "Three {}" }));
        }
    }

    [Test]
    public async Task Oversized_frame_is_rejected_before_a_delimiter_arrives()
    {
        (Socket serverSocket, Socket clientSocket) = await createConnectedSocketsAsync();
        using (clientSocket)
        using (ClientConnection connection = createConnection(4, serverSocket))
        await using (var clientStream = new NetworkStream(clientSocket, ownsSocket: false))
        {
            Task connectionTask = connection.RunAsync(CancellationToken.None);
            byte[] oversizedFrame = new byte[TcpServerOptions.DEFAULT_MAX_FRAME_LENGTH + 1];

            await clientStream.WriteAsync(oversizedFrame);

            InvalidDataException exception = Assert.ThrowsAsync<InvalidDataException>(async () =>
                await connectionTask.WaitAsync(test_timeout))!;

            Assert.That(exception.Message, Does.Contain("frame limit"));
        }
    }

    [Test]
    public async Task Maximum_sized_frame_is_forwarded()
    {
        byte[] maximumFrame = new byte[TcpServerOptions.DEFAULT_MAX_FRAME_LENGTH + 1];
        Array.Fill(maximumFrame, (byte)'a');
        maximumFrame[^1] = (byte)'\n';
        var protocol = new RecordingProtocol();

        (Socket serverSocket, Socket clientSocket) = await createConnectedSocketsAsync();
        using (clientSocket)
        using (ClientConnection connection = createConnection(5, serverSocket, protocol))
        await using (var clientStream = new NetworkStream(clientSocket, ownsSocket: false))
        {
            Task connectionTask = connection.RunAsync(CancellationToken.None);

            await clientStream.WriteAsync(maximumFrame);
            clientSocket.Shutdown(SocketShutdown.Send);
            await connectionTask.WaitAsync(test_timeout);

            Assert.That(protocol.Frames.Single(), Has.Length.EqualTo(
                TcpServerOptions.DEFAULT_MAX_FRAME_LENGTH));
        }
    }

    [Test]
    public async Task Unterminated_final_frame_is_rejected()
    {
        (Socket serverSocket, Socket clientSocket) = await createConnectedSocketsAsync();
        using (clientSocket)
        using (ClientConnection connection = createConnection(6, serverSocket))
        await using (var clientStream = new NetworkStream(clientSocket, ownsSocket: false))
        {
            Task connectionTask = connection.RunAsync(CancellationToken.None);

            await clientStream.WriteAsync("opaque frame"u8.ToArray());
            clientSocket.Shutdown(SocketShutdown.Send);

            InvalidDataException exception = Assert.ThrowsAsync<InvalidDataException>(async () =>
                await connectionTask.WaitAsync(test_timeout))!;

            Assert.That(exception.Message, Does.Contain("incomplete frame"));
        }
    }

    [Test]
    public async Task Cancellation_interrupts_an_idle_read()
    {
        (Socket serverSocket, Socket clientSocket) = await createConnectedSocketsAsync();
        using (clientSocket)
        using (ClientConnection connection = createConnection(7, serverSocket))
        using (var cancellation = new CancellationTokenSource())
        {
            Task connectionTask = connection.RunAsync(cancellation.Token);

            await cancellation.CancelAsync();

            Assert.That(async () => await connectionTask.WaitAsync(test_timeout),
                Throws.InstanceOf<OperationCanceledException>());
        }
    }

    [Test]
    public async Task Idle_connection_expires_at_the_frame_deadline()
    {
        (Socket serverSocket, Socket clientSocket) = await createConnectedSocketsAsync();
        using (clientSocket)
        using (ClientConnection connection = createConnection(
                   8,
                   serverSocket,
                   frameTimeout: TimeSpan.FromMilliseconds(250)))
        {
            Task connectionTask = connection.RunAsync(CancellationToken.None);

            TimeoutException exception = Assert.ThrowsAsync<TimeoutException>(async () =>
                await connectionTask.WaitAsync(test_timeout))!;

            Assert.That(exception.Message, Does.Contain("No complete frame"));
        }
    }

    [Test]
    public async Task Protocol_initialization_time_is_not_charged_to_the_inbound_frame_deadline()
    {
        (Socket serverSocket, Socket clientSocket) = await createConnectedSocketsAsync();
        var protocol = new RecordingProtocol(TimeSpan.FromMilliseconds(200));
        using (clientSocket)
        using (ClientConnection connection = createConnection(
                   16,
                   serverSocket,
                   protocol,
                   TimeSpan.FromMilliseconds(100)))
        await using (var clientStream = new NetworkStream(clientSocket, ownsSocket: false))
        {
            Task connectionTask = connection.RunAsync(CancellationToken.None);
            await clientStream.WriteAsync("Frame {}\n"u8.ToArray());
            clientSocket.Shutdown(SocketShutdown.Send);

            await connectionTask.WaitAsync(test_timeout);

            Assert.That(protocol.Frames.Single(), Is.EqualTo("Frame {}"u8.ToArray()));
        }
    }

    [Test]
    public async Task Connection_cannot_be_started_twice()
    {
        (Socket serverSocket, Socket clientSocket) = await createConnectedSocketsAsync();
        using (clientSocket)
        using (ClientConnection connection = createConnection(9, serverSocket))
        using (var cancellation = new CancellationTokenSource())
        {
            Task firstRun = connection.RunAsync(cancellation.Token);

            Assert.That(async () => await connection.RunAsync(CancellationToken.None),
                Throws.InstanceOf<InvalidOperationException>());

            await cancellation.CancelAsync();
            Assert.That(async () => await firstRun.WaitAsync(test_timeout),
                Throws.InstanceOf<OperationCanceledException>());
        }
    }

    [Test]
    public async Task Outbound_frames_are_transmitted_in_fifo_order()
    {
        (Socket serverSocket, Socket clientSocket) = await createConnectedSocketsAsync();
        using (clientSocket)
        using (ClientConnection connection = createConnection(12, serverSocket))
        await using (var clientStream = new NetworkStream(clientSocket, ownsSocket: false))
        {
            byte[] first = "First {}\n"u8.ToArray();
            byte[] second = "Second {}\n"u8.ToArray();
            byte[] expected = [.. first, .. second];

            await connection.SendFrameAsync(first);
            await connection.SendFrameAsync(second);
            Task connectionTask = connection.RunAsync(CancellationToken.None);

            var received = new byte[expected.Length];
            await clientStream.ReadExactlyAsync(received).AsTask().WaitAsync(test_timeout);

            Assert.That(received, Is.EqualTo(expected));

            clientSocket.Shutdown(SocketShutdown.Send);
            await connectionTask.WaitAsync(test_timeout);
        }
    }

    [Test]
    public async Task Full_outbound_queue_applies_cancellable_backpressure()
    {
        (Socket serverSocket, Socket clientSocket) = await createConnectedSocketsAsync();
        using (clientSocket)
        using (ClientConnection connection = createConnection(13, serverSocket))
        using (var cancellation = new CancellationTokenSource())
        {
            ReadOnlyMemory<byte> frame = "Queued {}\n"u8.ToArray();

            for (int index = 0; index < ClientConnection.OUTBOUND_QUEUE_CAPACITY; index++)
                await connection.SendFrameAsync(frame);

            await cancellation.CancelAsync();

            Assert.That(async () => await connection.SendFrameAsync(frame, cancellation.Token),
                Throws.InstanceOf<OperationCanceledException>());
        }
    }

    [Test]
    public async Task Closed_connection_rejects_new_outbound_frames()
    {
        (Socket serverSocket, Socket clientSocket) = await createConnectedSocketsAsync();
        using (clientSocket)
        {
            var connection = createConnection(14, serverSocket);
            connection.Dispose();

            Assert.That(
                async () => await connection.SendFrameAsync("TooLate {}\n"u8.ToArray()),
                Throws.InstanceOf<InvalidOperationException>());
        }
    }

    [Test]
    public async Task Oversized_outbound_frame_is_rejected_before_queueing()
    {
        (Socket serverSocket, Socket clientSocket) = await createConnectedSocketsAsync();
        using (clientSocket)
        using (ClientConnection connection = createConnection(15, serverSocket))
        {
            var oversizedFrame = new byte[TcpServerOptions.DEFAULT_MAX_FRAME_LENGTH + 2];
            oversizedFrame[^1] = (byte)'\n';

            InvalidDataException exception = Assert.ThrowsAsync<InvalidDataException>(async () =>
                await connection.SendFrameAsync(oversizedFrame))!;

            Assert.That(exception.Message, Does.Contain("Outbound frame length"));
        }
    }

    [Test]
    public async Task Outbound_frame_without_its_delimiter_is_rejected_before_queueing()
    {
        (Socket serverSocket, Socket clientSocket) = await createConnectedSocketsAsync();
        using (clientSocket)
        using (ClientConnection connection = createConnection(17, serverSocket))
        {
            InvalidDataException exception = Assert.ThrowsAsync<InvalidDataException>(async () =>
                await connection.SendFrameAsync("MissingDelimiter {}"u8.ToArray()))!;

            Assert.That(exception.Message, Does.Contain("LF delimiter"));
        }
    }

    private static async Task<(Socket Server, Socket Client)> createConnectedSocketsAsync()
    {
        using var listener = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
        listener.Bind(new IPEndPoint(IPAddress.Loopback, 0));
        listener.Listen(1);

        var client = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
        Task<Socket> acceptTask = listener.AcceptAsync();

        await client.ConnectAsync(listener.LocalEndPoint!);
        Socket server = await acceptTask;

        return (server, client);
    }

    private static ClientConnection createConnection(
        long connectionId,
        Socket socket,
        RecordingProtocol? protocol = null,
        TimeSpan? frameTimeout = null)
    {
        return new ClientConnection(
            connectionId,
            socket,
            TcpServerOptions.DEFAULT_MAX_FRAME_LENGTH,
            frameTimeout ?? TimeSpan.FromSeconds(5),
            protocol ?? new RecordingProtocol());
    }

    /// <summary>
    /// Records opaque complete frames so transport tests do not depend on Chobby commands or JSON.
    /// </summary>
    private sealed class RecordingProtocol(TimeSpan? initializationDelay = null) : IClientProtocol
    {
        public List<byte[]> Frames { get; } = [];

        public IClientProtocolSession CreateSession(
            IConnectionFrameSender sender,
            int maxFrameLength) => new RecordingSession(Frames, initializationDelay);
    }

    /// <summary>
    /// Implements the smallest inert protocol lifecycle needed to observe transport forwarding.
    /// </summary>
    private sealed class RecordingSession(
        List<byte[]> frames,
        TimeSpan? initializationDelay) : IClientProtocolSession
    {
        public async ValueTask InitializeAsync(CancellationToken cancellationToken)
        {
            if (initializationDelay is { } delay)
                await Task.Delay(delay, cancellationToken);
            else
                cancellationToken.ThrowIfCancellationRequested();
        }

        public ValueTask ProcessFrameAsync(
            ReadOnlySequence<byte> frame,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            frames.Add(frame.ToArray());
            return ValueTask.CompletedTask;
        }
    }
}
