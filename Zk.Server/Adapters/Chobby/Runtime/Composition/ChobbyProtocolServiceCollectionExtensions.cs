using System.Reflection;
using Zk.Server.Adapters.Chobby.Runtime.Connection;
using Zk.Server.Adapters.Chobby.Runtime.Dispatch;
using Zk.Server.Adapters.Chobby.Runtime.Wire;
using Zk.Server.Networking.Tcp;

namespace Zk.Server.Adapters.Chobby.Runtime.Composition;

/// <summary>
/// Registers the bounded Chobby protocol module without per-feature composition-root edits.
/// </summary>
internal static class ChobbyProtocolServiceCollectionExtensions
{
    /// <summary>
    /// Discovers, validates, and registers protocol contracts and adapters from one owned assembly.
    /// </summary>
    /// <param name="services">The server service collection to populate.</param>
    /// <param name="assembly">The explicit finite assembly permitted to contain protocol types.</param>
    /// <returns><paramref name="services"/> for registration chaining.</returns>
    public static IServiceCollection AddChobbyProtocol(
        this IServiceCollection services,
        Assembly assembly)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(assembly);

        Type[] types = assembly.DefinedTypes
            .Select(type => type.AsType())
            .OrderBy(type => type.FullName, StringComparer.Ordinal)
            .ToArray();
        ChobbyProtocolCatalog catalog = ChobbyProtocolCatalog.Create(types);

        services.AddSingleton(catalog);

        foreach (Type implementationType in types.Where(isConcrete))
        {
            foreach (Type serviceType in implementationType.GetInterfaces())
            {
                if (!serviceType.IsGenericType)
                    continue;

                Type openServiceType = serviceType.GetGenericTypeDefinition();

                if (openServiceType == typeof(IClientMessageAdapter<>))
                    services.AddScoped(serviceType, implementationType);
                else if (openServiceType == typeof(IClientMessageValidator<>))
                    services.AddSingleton(serviceType, implementationType);
            }
        }

        Type[] initializerTypes = types
            .Where(isConcrete)
            .Where(type => typeof(IClientConnectionInitializer).IsAssignableFrom(type))
            .ToArray();

        if (initializerTypes.Length != 1)
        {
            throw new InvalidOperationException(
                $"The Chobby protocol requires exactly one {nameof(IClientConnectionInitializer)}; " +
                $"discovered {initializerTypes.Length}.");
        }

        services.AddSingleton(typeof(IClientConnectionInitializer), initializerTypes[0]);
        services.AddSingleton<ServerMessageSerializer>();
        services.AddSingleton<ClientMessageDispatcher>();
        services.AddSingleton<IClientProtocol, ChobbyProtocol>();

        return services;
    }

    private static bool isConcrete(Type type) => !type.IsAbstract && !type.IsInterface;
}
