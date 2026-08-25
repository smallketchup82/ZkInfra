using Microsoft.Extensions.Logging.Console;

namespace Zk.Server.Observability;

/// <summary>
/// Configures Neo's built-in human-readable console logging provider.
/// </summary>
internal static class HostApplicationBuilderExtensions
{
    /// <summary>
    /// Uses concise, single-line plaintext output in every environment while retaining the
    /// standard <see cref="ILogger"/> abstraction and structured state at call sites. Terminals
    /// that support colour receive the built-in level colouring automatically.
    /// </summary>
    /// <param name="builder">The application host being configured.</param>
    public static void ConfigureNeoLogging(this HostApplicationBuilder builder)
    {
        builder.Logging.ClearProviders();
        builder.Logging.AddSimpleConsole(options =>
        {
            options.ColorBehavior = LoggerColorBehavior.Default;
            options.SingleLine = true;
            options.TimestampFormat = "HH:mm:ss.fff ";
            options.UseUtcTimestamp = true;
        });
    }
}
