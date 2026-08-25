using System.Buffers;
#if DEBUG
using System.Text;
#endif
using Zk.Server.Adapters.Chobby.Runtime.Dispatch;
using Zk.Server.Adapters.Chobby.Runtime.Wire;
using Zk.Server.Networking.Tcp;

namespace Zk.Server.Adapters.Chobby.Runtime.Connection;

/// <summary>
/// Adapts framed TCP connections to the selected Chobby command and JSON protocol.
/// </summary>
/// <remarks>
/// This singleton contains immutable protocol services only. Each call to
/// <see cref="CreateSession"/> creates the connection-bound response context used by initialization
/// and ordered frame dispatch.
/// </remarks>
internal sealed class ChobbyProtocol : IClientProtocol
{
    private readonly ClientMessageDispatcher dispatcher;
    private readonly ServerMessageSerializer serializer;
    private readonly IClientConnectionInitializer initializer;
#if DEBUG
    private readonly ILogger<ChobbyProtocol> logger;
#endif

    public ChobbyProtocol(
        ClientMessageDispatcher dispatcher,
        ServerMessageSerializer serializer,
        IClientConnectionInitializer initializer
#if DEBUG
        , ILogger<ChobbyProtocol> logger
#endif
        )
    {
        ArgumentNullException.ThrowIfNull(dispatcher);
        ArgumentNullException.ThrowIfNull(serializer);
        ArgumentNullException.ThrowIfNull(initializer);
#if DEBUG
        ArgumentNullException.ThrowIfNull(logger);
#endif

        this.dispatcher = dispatcher;
        this.serializer = serializer;
        this.initializer = initializer;
#if DEBUG
        this.logger = logger;
#endif
    }

    /// <inheritdoc />
    public IClientProtocolSession CreateSession(
        IConnectionFrameSender sender,
        int maxFrameLength)
    {
        var context = new ClientMessageContext(
            sender,
            serializer,
            maxFrameLength
#if DEBUG
            , logger
#endif
        );
        return new Session(
            dispatcher,
            initializer,
            context
#if DEBUG
            , logger
#endif
        );
    }

    /// <summary>
    /// Owns Chobby initialization and dispatch context for exactly one TCP connection.
    /// </summary>
    private sealed class Session : IClientProtocolSession
    {
        private readonly ClientMessageDispatcher dispatcher;
        private readonly IClientConnectionInitializer initializer;
        private readonly ClientMessageContext context;
#if DEBUG
        private readonly ILogger<ChobbyProtocol> logger;
#endif

        public Session(
            ClientMessageDispatcher dispatcher,
            IClientConnectionInitializer initializer,
            ClientMessageContext context
#if DEBUG
            , ILogger<ChobbyProtocol> logger
#endif
            )
        {
            this.dispatcher = dispatcher;
            this.initializer = initializer;
            this.context = context;
#if DEBUG
            this.logger = logger;
#endif
        }

        /// <inheritdoc />
        public ValueTask InitializeAsync(CancellationToken cancellationToken) =>
            initializer.InitializeAsync(context, cancellationToken);

        /// <inheritdoc />
        public ValueTask ProcessFrameAsync(
            ReadOnlySequence<byte> frame,
            CancellationToken cancellationToken)
        {
#if DEBUG
            // Development-only wire inspection intentionally exposes credential-bearing payloads.
            // Keep this block compile-time excluded from Release builds.
            logger.LogDebug(
                new EventId(1111, "RawClientFrameReceived"),
                "Connection {ConnectionId} sent raw frame: {RawFrame}",
                context.ConnectionId,
                string.Concat(
                    frame.IsSingleSegment
                        ? Encoding.UTF8.GetString(frame.FirstSpan)
                        : Encoding.UTF8.GetString(frame.ToArray()),
                    "\\n"));
#endif
            ParsedClientFrame parsedFrame = ClientMessageParser.Parse(frame);
            return dispatcher.DispatchAsync(parsedFrame, context, cancellationToken);
        }
    }
}
