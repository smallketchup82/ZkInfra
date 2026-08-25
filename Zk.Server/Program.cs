using Zk.Server.Hosting;
using Zk.Server.Networking.Tcp;
using Zk.Server.Observability;

namespace Zk.Server;

/// <summary>
/// Composes and runs the Neo server host.
/// </summary>
public static class Program
{
    public static async Task Main(string[] args)
    {
        HostApplicationBuilder builder = Host.CreateApplicationBuilder(args);
        builder.ConfigureNeoLogging();
        builder.Services.AddNeoServer(builder.Configuration);

        using IHost host = builder.Build();
        await host.RunAsync();
    }
}
