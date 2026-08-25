using Microsoft.Extensions.Options;
using Zk.Server.Adapters.Chobby.Runtime;
using Zk.Server.Adapters.Chobby.Runtime.Composition;
using Zk.Server.Adapters.Chobby.Runtime.Connection;
using Zk.Server.Configuration;
using Zk.Server.Networking.Tcp;

namespace Zk.Server.Hosting;

/// <summary>
/// Provides the server-tier composition rules used by Neo's application host.
/// </summary>
internal static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers validated TCP configuration, connection construction, and the hosted listener.
    /// </summary>
    /// <param name="services">The host service collection to populate.</param>
    /// <param name="configuration">The composed host configuration.</param>
    /// <returns><paramref name="services"/> for registration chaining.</returns>
    public static IServiceCollection AddNeoServer(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        IConfigurationSection tcpSection =
            configuration.GetRequiredSection(TcpServerOptions.SECTION_NAME);

        services
            .AddOptions<TcpServerOptions>()
            .Bind(tcpSection, binder => binder.ErrorOnUnknownConfiguration = true)
            .ValidateOnStart();

        services.AddSingleton<IValidateOptions<TcpServerOptions>, TcpServerOptionsValidator>();
        services.AddChobbyProtocol(typeof(ChobbyProtocol).Assembly);
        services.AddSingleton<IClientConnectionFactory, ClientConnectionFactory>();
        services.AddHostedService<TcpServer>();

        return services;
    }
}
