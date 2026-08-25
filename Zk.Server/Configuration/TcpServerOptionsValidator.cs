using System.Net;
using Microsoft.Extensions.Options;

namespace Zk.Server.Configuration;

/// <summary>
/// Rejects invalid or unsafe TCP deployment settings before the listener reports readiness.
/// </summary>
internal sealed class TcpServerOptionsValidator : IValidateOptions<TcpServerOptions>
{
    /// <inheritdoc />
    public ValidateOptionsResult Validate(string? name, TcpServerOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);

        var failures = new List<string>();

        if (!IPAddress.TryParse(options.Address, out _))
            failures.Add($"{TcpServerOptions.SECTION_NAME}:Address must be an IPv4 or IPv6 address.");

        if (options.Port is < 1 or > IPEndPoint.MaxPort)
            failures.Add($"{TcpServerOptions.SECTION_NAME}:Port must be between 1 and 65535.");

        if (options.Backlog is <= 0 or > TcpServerOptions.ABSOLUTE_MAX_BACKLOG)
        {
            failures.Add(
                $"{TcpServerOptions.SECTION_NAME}:Backlog must be between 1 and " +
                $"{TcpServerOptions.ABSOLUTE_MAX_BACKLOG}.");
        }

        if (options.MaxConcurrentClients is <= 0 or > TcpServerOptions.ABSOLUTE_MAX_CONCURRENT_CLIENTS)
        {
            failures.Add(
                $"{TcpServerOptions.SECTION_NAME}:MaxConcurrentClients must be between 1 and " +
                $"{TcpServerOptions.ABSOLUTE_MAX_CONCURRENT_CLIENTS}.");
        }

        if (options.MaxFrameLength is <= 0 or > TcpServerOptions.ABSOLUTE_MAX_FRAME_LENGTH)
        {
            failures.Add(
                $"{TcpServerOptions.SECTION_NAME}:MaxFrameLength must be between 1 and " +
                $"{TcpServerOptions.ABSOLUTE_MAX_FRAME_LENGTH} bytes.");
        }

        if (options.FrameTimeout <= TimeSpan.Zero ||
            options.FrameTimeout > TcpServerOptions.ABSOLUTE_MAX_FRAME_TIMEOUT)
        {
            failures.Add(
                $"{TcpServerOptions.SECTION_NAME}:FrameTimeout must be greater than zero and no more than " +
                $"{TcpServerOptions.ABSOLUTE_MAX_FRAME_TIMEOUT}.");
        }

        return failures.Count == 0
            ? ValidateOptionsResult.Success
            : ValidateOptionsResult.Fail(failures);
    }
}
