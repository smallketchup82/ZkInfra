using System.Net;
using System.Net.Sockets;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Zk.Server.Adapters.Chobby.Runtime;
using Zk.Server.Adapters.Chobby.Runtime.Composition;
using Zk.Server.Adapters.Chobby.Runtime.Connection;
using Zk.Server.Configuration;
using Zk.Server.Networking.Tcp;

namespace Zk.Server.Tests.Networking.Tcp;

/// <summary>
/// Exercises listener concurrency, rejection, startup failure, and graceful shutdown through real
/// loopback sockets.
/// </summary>
[TestFixture]
public sealed class TcpServerTests
{
    private static readonly TimeSpan test_timeout = TimeSpan.FromSeconds(5);
    private static ReadOnlySpan<byte> expected_welcome =>
        "Welcome {\"UserCount\":0,\"Version\":\"Neo\",\"UserCountLimited\":false}\n"u8;
    private static ReadOnlySpan<byte> sample_login =>
        "Login {\"LobbyVersion\":\"Chobby\",\"InstallID\":\"sample-install\",\"Name\":\"test\",\"Dlc\":[842950,842951,842952],\"UserID\":\"sample-user\",\"PasswordHash\":\"sample-hash\",\"ClientType\":1}\n"u8;
    private static ReadOnlySpan<byte> expected_login_response =>
        "LoginResponse {\"Name\":\"test\",\"ResultCode\":0}\n"u8;

    [Test]
    public async Task Server_accepts_multiple_clients_concurrently()
    {
        using var server = createServer(maxConcurrentClients: 16);
        await server.StartAsync(CancellationToken.None);

        var endpoint = (IPEndPoint)server.BoundEndpoint!;
        Task[] clients = Enumerable.Range(0, 16)
            .Select(_ => connectAndExchangeAsync(endpoint))
            .ToArray();

        await Task.WhenAll(clients).WaitAsync(test_timeout);
        await stopServerAsync(server);
    }

    [Test]
    public async Task Server_sends_welcome_before_client_input_and_keeps_unknown_command_connected()
    {
        using var server = createServer(maxConcurrentClients: 1);
        await server.StartAsync(CancellationToken.None);

        var endpoint = (IPEndPoint)server.BoundEndpoint!;
        using var client = new Socket(endpoint.AddressFamily, SocketType.Stream, ProtocolType.Tcp);
        await client.ConnectAsync(endpoint);
        await using var stream = new NetworkStream(client, ownsSocket: false);

        await assertWelcomeAsync(stream);
        await stream.WriteAsync("Unknown {}\n"u8.ToArray());
        await stream.WriteAsync("Ping {}\n"u8.ToArray());

        Assert.That(client.Connected, Is.True);

        client.Shutdown(SocketShutdown.Send);
        await stopServerAsync(server);
    }

    [Test]
    public async Task Server_returns_ordered_sample_responses_for_repeated_typed_logins()
    {
        using var server = createServer(maxConcurrentClients: 1);
        await server.StartAsync(CancellationToken.None);

        var endpoint = (IPEndPoint)server.BoundEndpoint!;
        using var client = new Socket(endpoint.AddressFamily, SocketType.Stream, ProtocolType.Tcp);
        await client.ConnectAsync(endpoint);
        await using var stream = new NetworkStream(client, ownsSocket: false);

        await assertWelcomeAsync(stream);
        byte[] repeatedLogin = [.. sample_login, .. sample_login];
        await stream.WriteAsync(repeatedLogin);

        byte[] expected = [.. expected_login_response, .. expected_login_response];
        var actual = new byte[expected.Length];
        await stream.ReadExactlyAsync(actual).AsTask().WaitAsync(test_timeout);

        Assert.That(actual, Is.EqualTo(expected));

        client.Shutdown(SocketShutdown.Send);
        await stopServerAsync(server);
    }

    [Test]
    public async Task Malformed_typed_login_closes_only_its_connection()
    {
        using var server = createServer(maxConcurrentClients: 1);
        await server.StartAsync(CancellationToken.None);

        var endpoint = (IPEndPoint)server.BoundEndpoint!;
        using (var malformedClient = new Socket(
                   endpoint.AddressFamily,
                   SocketType.Stream,
                   ProtocolType.Tcp))
        {
            await malformedClient.ConnectAsync(endpoint);
            await using var malformedStream = new NetworkStream(malformedClient, ownsSocket: false);
            await assertWelcomeAsync(malformedStream);
            await malformedStream.WriteAsync("Login {}\n"u8.ToArray());

            var response = new byte[1];
            int bytesRead = await malformedStream.ReadAsync(response).AsTask().WaitAsync(test_timeout);
            Assert.That(bytesRead, Is.Zero);
        }

        using var healthyClient = new Socket(endpoint.AddressFamily, SocketType.Stream, ProtocolType.Tcp);
        await healthyClient.ConnectAsync(endpoint);
        await using var healthyStream = new NetworkStream(healthyClient, ownsSocket: false);
        await assertWelcomeAsync(healthyStream);

        healthyClient.Shutdown(SocketShutdown.Send);
        await stopServerAsync(server);
    }

    [Test]
    public async Task Server_rejects_connections_above_the_concurrent_limit()
    {
        using var server = createServer(maxConcurrentClients: 1);
        await server.StartAsync(CancellationToken.None);

        var endpoint = (IPEndPoint)server.BoundEndpoint!;
        using var firstClient = new Socket(endpoint.AddressFamily, SocketType.Stream, ProtocolType.Tcp);
        await firstClient.ConnectAsync(endpoint);
        await using var firstStream = new NetworkStream(firstClient, ownsSocket: false);

        await assertWelcomeAsync(firstStream);

        using var rejectedClient = new Socket(endpoint.AddressFamily, SocketType.Stream, ProtocolType.Tcp);
        await rejectedClient.ConnectAsync(endpoint);
        await using var rejectedStream = new NetworkStream(rejectedClient, ownsSocket: false);
        var response = new byte[1];

        int bytesRead = await rejectedStream.ReadAsync(response).AsTask().WaitAsync(test_timeout);
        Assert.That(bytesRead, Is.Zero);

        firstClient.Shutdown(SocketShutdown.Send);
        await stopServerAsync(server);
    }

    [Test]
    public async Task Server_shutdown_closes_idle_clients_without_hanging()
    {
        using var server = createServer(maxConcurrentClients: 1);
        await server.StartAsync(CancellationToken.None);

        var endpoint = (IPEndPoint)server.BoundEndpoint!;
        using var client = new Socket(endpoint.AddressFamily, SocketType.Stream, ProtocolType.Tcp);
        await client.ConnectAsync(endpoint);
        await using var stream = new NetworkStream(client, ownsSocket: false);

        await assertWelcomeAsync(stream);
        await stopServerAsync(server);

        var response = new byte[1];
        int bytesRead = await stream.ReadAsync(response).AsTask().WaitAsync(test_timeout);

        Assert.That(bytesRead, Is.Zero);
    }

    [Test]
    public void Server_start_reports_a_port_binding_failure()
    {
        using var occupyingSocket = new Socket(
            AddressFamily.InterNetwork,
            SocketType.Stream,
            ProtocolType.Tcp);
        occupyingSocket.Bind(new IPEndPoint(IPAddress.Loopback, 0));
        occupyingSocket.Listen(1);

        var occupiedEndpoint = (IPEndPoint)occupyingSocket.LocalEndPoint!;
        using TestTcpServer server = createServer(
            maxConcurrentClients: 1,
            address: occupiedEndpoint.Address,
            port: occupiedEndpoint.Port);

        Assert.That(async () => await server.StartAsync(CancellationToken.None),
            Throws.InstanceOf<SocketException>());
    }

    private static TestTcpServer createServer(
        int maxConcurrentClients,
        IPAddress? address = null,
        int port = 0)
    {
        var configuredOptions = new TcpServerOptions
        {
            Address = (address ?? IPAddress.Loopback).ToString(),
            Port = port,
            Backlog = 32,
            MaxConcurrentClients = maxConcurrentClients,
            MaxFrameLength = TcpServerOptions.DEFAULT_MAX_FRAME_LENGTH,
            FrameTimeout = TimeSpan.FromSeconds(5),
        };

        IOptions<TcpServerOptions> options = Options.Create(configuredOptions);
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddChobbyProtocol(typeof(ChobbyProtocol).Assembly);
        ServiceProvider provider = services.BuildServiceProvider(validateScopes: true);
        IClientProtocol protocol = provider.GetRequiredService<IClientProtocol>();

        var server = new TcpServer(
            options,
            new ClientConnectionFactory(options, protocol),
            NullLogger<TcpServer>.Instance);

        return new TestTcpServer(server, provider);
    }

    private static async Task connectAndExchangeAsync(IPEndPoint endpoint)
    {
        using var client = new Socket(endpoint.AddressFamily, SocketType.Stream, ProtocolType.Tcp);
        await client.ConnectAsync(endpoint);
        await using var stream = new NetworkStream(client, ownsSocket: false);

        await assertWelcomeAsync(stream);
        await stream.WriteAsync("Test {}\n"u8.ToArray());
        client.Shutdown(SocketShutdown.Send);
    }

    private static async Task assertWelcomeAsync(NetworkStream stream)
    {
        byte[] response = new byte[expected_welcome.Length];
        await stream.ReadExactlyAsync(response).AsTask().WaitAsync(test_timeout);

        Assert.That(response, Is.EqualTo(expected_welcome.ToArray()));
    }

    private static async Task stopServerAsync(TestTcpServer server)
    {
        using var shutdownTimeout = new CancellationTokenSource(test_timeout);
        await server.StopAsync(shutdownTimeout.Token);
    }

    /// <summary>
    /// Owns the listener and its protocol service provider for one isolated integration test.
    /// </summary>
    private sealed class TestTcpServer(TcpServer server, ServiceProvider services) : IDisposable
    {
        public EndPoint? BoundEndpoint => server.BoundEndpoint;

        public Task StartAsync(CancellationToken cancellationToken) =>
            server.StartAsync(cancellationToken);

        public Task StopAsync(CancellationToken cancellationToken) =>
            server.StopAsync(cancellationToken);

        public void Dispose()
        {
            server.Dispose();
            services.Dispose();
        }
    }
}
