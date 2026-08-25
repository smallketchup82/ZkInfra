using System.Net;
using System.Net.Sockets;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Zk.Server.Adapters.Chobby.Accounts;
using Zk.Server.Configuration;
using Zk.Server.Hosting;
using Zk.Server.Networking.Tcp;
using Zk.Server.Adapters.Chobby.Runtime;
using Zk.Server.Adapters.Chobby.Runtime.Dispatch;

namespace Zk.Server.Tests.Hosting;

/// <summary>
/// Verifies the real Generic Host composition, configuration binding, validation, and listener
/// readiness boundary.
/// </summary>
[TestFixture]
public sealed class NeoHostTests
{
    private static readonly TimeSpan test_timeout = TimeSpan.FromSeconds(5);

    [Test]
    public async Task Host_resolves_configuration_and_starts_the_tcp_service()
    {
        int port = reserveAvailablePort();
        HostApplicationBuilder builder = Host.CreateEmptyApplicationBuilder(null);

        builder.Configuration.AddInMemoryCollection(new Dictionary<string, string?>
        {
            [$"{TcpServerOptions.SECTION_NAME}:Address"] = IPAddress.Loopback.ToString(),
            [$"{TcpServerOptions.SECTION_NAME}:Port"] = port.ToString(),
            [$"{TcpServerOptions.SECTION_NAME}:Backlog"] = "24",
            [$"{TcpServerOptions.SECTION_NAME}:MaxConcurrentClients"] = "12",
            [$"{TcpServerOptions.SECTION_NAME}:MaxFrameLength"] = "4096",
            [$"{TcpServerOptions.SECTION_NAME}:FrameTimeout"] = "00:00:30",
        });
        builder.Logging.ClearProviders();
        builder.Services.AddNeoServer(builder.Configuration);

        using IHost host = builder.Build();
        using var timeout = new CancellationTokenSource(test_timeout);

        await host.StartAsync(timeout.Token);

        TcpServer server = host.Services
            .GetServices<IHostedService>()
            .OfType<TcpServer>()
            .Single();
        TcpServerOptions options = host.Services
            .GetRequiredService<IOptions<TcpServerOptions>>()
            .Value;
        using IServiceScope firstScope = host.Services.CreateScope();
        using IServiceScope secondScope = host.Services.CreateScope();
        IClientMessageAdapter<LoginClientMessage> firstLoginAdapter = firstScope.ServiceProvider
            .GetRequiredService<IClientMessageAdapter<LoginClientMessage>>();
        IClientMessageAdapter<LoginClientMessage> repeatedLoginAdapter = firstScope.ServiceProvider
            .GetRequiredService<IClientMessageAdapter<LoginClientMessage>>();
        IClientMessageAdapter<LoginClientMessage> secondLoginAdapter = secondScope.ServiceProvider
            .GetRequiredService<IClientMessageAdapter<LoginClientMessage>>();
        ChobbyProtocolCatalog catalog = host.Services
            .GetRequiredService<ChobbyProtocolCatalog>();

        Assert.Multiple(() =>
        {
            Assert.That(server.BoundEndpoint, Is.EqualTo(new IPEndPoint(IPAddress.Loopback, port)));
            Assert.That(options.Backlog, Is.EqualTo(24));
            Assert.That(options.MaxConcurrentClients, Is.EqualTo(12));
            Assert.That(options.MaxFrameLength, Is.EqualTo(4096));
            Assert.That(options.FrameTimeout, Is.EqualTo(TimeSpan.FromSeconds(30)));
            Assert.That(repeatedLoginAdapter, Is.SameAs(firstLoginAdapter));
            Assert.That(secondLoginAdapter, Is.Not.SameAs(firstLoginAdapter));
            Assert.That(catalog.TryGetClientMessage("Login", out _), Is.True);
        });

        await host.StopAsync(timeout.Token);
    }

    [Test]
    public void Host_rejects_invalid_configuration_before_listening()
    {
        HostApplicationBuilder builder = Host.CreateEmptyApplicationBuilder(null);

        builder.Configuration.AddInMemoryCollection(new Dictionary<string, string?>
        {
            [$"{TcpServerOptions.SECTION_NAME}:Address"] = "not-an-address",
        });
        builder.Logging.ClearProviders();
        builder.Services.AddNeoServer(builder.Configuration);

        using IHost host = builder.Build();

        Assert.That(
            async () => await host.StartAsync(CancellationToken.None),
            Throws.InstanceOf<OptionsValidationException>());
    }

    [Test]
    public void Host_rejects_unknown_tcp_configuration_keys()
    {
        HostApplicationBuilder builder = Host.CreateEmptyApplicationBuilder(null);

        builder.Configuration.AddInMemoryCollection(new Dictionary<string, string?>
        {
            [$"{TcpServerOptions.SECTION_NAME}:Address"] = IPAddress.Loopback.ToString(),
            [$"{TcpServerOptions.SECTION_NAME}:UnexpectedSetting"] = "true",
        });
        builder.Logging.ClearProviders();
        builder.Services.AddNeoServer(builder.Configuration);

        using IHost host = builder.Build();

        Assert.That(
            async () => await host.StartAsync(CancellationToken.None),
            Throws.InstanceOf<InvalidOperationException>());
    }

    private static int reserveAvailablePort()
    {
        using var socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
        socket.Bind(new IPEndPoint(IPAddress.Loopback, 0));
        return ((IPEndPoint)socket.LocalEndPoint!).Port;
    }
}
