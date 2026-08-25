using System.Buffers;
using System.Text.Json;
using Zk.Server.Adapters.Chobby.Runtime.Connection;
using Zk.Server.Adapters.Chobby.Runtime.Messages;
using Zk.Server.Adapters.Chobby.Runtime.Wire;

namespace Zk.Server.Adapters.Chobby.Runtime.Dispatch;

/// <summary>
/// Routes parsed Chobby commands through immutable typed descriptors and short-lived adapter scopes.
/// </summary>
/// <remarks>
/// The dispatcher contains no feature branches. It materializes strict JSON before invoking an
/// adapter and applies the existing no-response policy to structurally valid unsupported commands.
/// </remarks>
internal sealed class ClientMessageDispatcher
{
    private readonly ChobbyProtocolCatalog catalog;
    private readonly IServiceScopeFactory scopeFactory;
    private readonly ILogger<ClientMessageDispatcher> logger;

    public ClientMessageDispatcher(
        ChobbyProtocolCatalog catalog,
        IServiceScopeFactory scopeFactory,
        ILogger<ClientMessageDispatcher> logger)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        ArgumentNullException.ThrowIfNull(scopeFactory);
        ArgumentNullException.ThrowIfNull(logger);

        this.catalog = catalog;
        this.scopeFactory = scopeFactory;
        this.logger = logger;
    }

    /// <summary>
    /// Deserializes, validates, and invokes one parsed command before pooled payload bytes are freed.
    /// </summary>
    /// <param name="frame">The validated command and unmaterialized payload.</param>
    /// <param name="context">The response context for the originating connection.</param>
    /// <param name="cancellationToken">Cancels deserialization-adjacent application processing.</param>
    /// <returns>A task that completes after the selected adapter finishes.</returns>
    public async ValueTask DispatchAsync(
        ParsedClientFrame frame,
        ClientMessageContext context,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        cancellationToken.ThrowIfCancellationRequested();

        if (!catalog.TryGetClientMessage(frame.Command, out ClientMessageDescriptor? descriptor))
        {
            validateJsonObject(frame.Payload);
            logger.LogDebug(
                new EventId(1109, "UnsupportedCommand"),
                "Connection {ConnectionId} sent unsupported command {Command} in a {FrameLength}-byte frame",
                context.ConnectionId,
                frame.Command,
                frame.FrameLength);
            return;
        }

        logger.LogDebug(
            new EventId(1110, "CommandReceived"),
            "Connection {ConnectionId} sent command {Command} in a {FrameLength}-byte frame",
            context.ConnectionId,
            frame.Command,
            frame.FrameLength);

        IClientMessage message = descriptor.Deserialize(frame.Payload);
        await using AsyncServiceScope scope = scopeFactory.CreateAsyncScope();
        await descriptor.InvokeAsync(scope.ServiceProvider, message, context, cancellationToken);
    }

    private static void validateJsonObject(ReadOnlySequence<byte> payload)
    {
        try
        {
            var reader = new Utf8JsonReader(payload, isFinalBlock: true, state: default);

            if (!reader.Read() || reader.TokenType != JsonTokenType.StartObject)
                throw new InvalidDataException("A protocol payload must be a JSON object.");

            reader.Skip();

            if (reader.Read())
                throw new InvalidDataException("A protocol payload must contain one JSON object.");
        }
        catch (JsonException exception)
        {
            throw new InvalidDataException("A protocol payload must contain valid UTF-8 JSON.", exception);
        }
    }
}
