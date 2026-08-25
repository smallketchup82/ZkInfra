using System.Net;
using System.Net.Sockets;
using Microsoft.Extensions.Options;
using Zk.Server.Configuration;

namespace Zk.Server.Networking.Tcp;

/// <summary>
/// Owns Neo's TCP listener, accepts clients within configured bounds, and supervises each
/// connection until shutdown.
/// </summary>
/// <remarks>
/// The server owns the listening socket and tracked connection tasks. Each accepted socket is
/// transferred to a <see cref="ClientConnection"/>, which becomes responsible for disposing it.
/// Expected client failures are contained at this boundary so one connection cannot terminate the
/// listener.
/// </remarks>
internal sealed class TcpServer : BackgroundService
{
    private readonly IPEndPoint endpoint;
    private readonly int backlog;
    private readonly int maxConcurrentClients;
    private readonly IClientConnectionFactory connectionFactory;
    private readonly ILogger<TcpServer> logger;
    private readonly TaskCompletionSource startupCompletion =
        new(TaskCreationOptions.RunContinuationsAsynchronously);
    private long nextConnectionId;

    public TcpServer(
        IOptions<TcpServerOptions> options,
        IClientConnectionFactory connectionFactory,
        ILogger<TcpServer> logger)
    {
        ArgumentNullException.ThrowIfNull(options);
        ArgumentNullException.ThrowIfNull(connectionFactory);
        ArgumentNullException.ThrowIfNull(logger);

        TcpServerOptions configuredOptions = options.Value;

        endpoint = new IPEndPoint(IPAddress.Parse(configuredOptions.Address), configuredOptions.Port);
        backlog = configuredOptions.Backlog;
        maxConcurrentClients = configuredOptions.MaxConcurrentClients;
        this.connectionFactory = connectionFactory;
        this.logger = logger;
    }

    /// <summary>
    /// Gets the actual endpoint after the listener has bound successfully.
    /// </summary>
    internal EndPoint? BoundEndpoint { get; private set; }

    /// <summary>
    /// Starts the background listener and delays host readiness until socket binding succeeds.
    /// </summary>
    /// <param name="cancellationToken">Cancels startup while readiness is pending.</param>
    /// <returns>A task that completes after the listener is ready.</returns>
    public override async Task StartAsync(CancellationToken cancellationToken)
    {
        await base.StartAsync(cancellationToken);
        await startupCompletion.Task.WaitAsync(cancellationToken);
    }

    /// <summary>
    /// Runs the accept loop, rejects clients above the configured limit, and drains all tracked
    /// connections during shutdown.
    /// </summary>
    /// <param name="stoppingToken">Signals that the host is stopping.</param>
    /// <returns>A task representing the complete listener lifetime.</returns>
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var listener = new Socket(endpoint.AddressFamily, SocketType.Stream, ProtocolType.Tcp);
        var clientTasks = new List<Task>(maxConcurrentClients);

        try
        {
            listener.Bind(endpoint);
            listener.Listen(backlog);
            var boundEndpoint = (IPEndPoint)listener.LocalEndPoint!;
            BoundEndpoint = boundEndpoint;
            startupCompletion.TrySetResult();

            logger.LogInformation(
                new EventId(1000, "Listening"),
                "TCP server listening on port {Port}",
                boundEndpoint.Port);

            while (!stoppingToken.IsCancellationRequested)
            {
                Socket client = await listener.AcceptAsync(stoppingToken);
                await removeCompletedTasksAsync(clientTasks);

                if (clientTasks.Count >= maxConcurrentClients)
                {
                    logger.LogWarning(
                        new EventId(1101, "ConnectionRejected"),
                        "Rejected a connection because the limit of {ConnectionLimit} was reached",
                        maxConcurrentClients);
                    client.Dispose();
                    continue;
                }

                long connectionId = Interlocked.Increment(ref nextConnectionId);
                logger.LogInformation(
                    new EventId(1100, "ConnectionAccepted"),
                    "Connection {ConnectionId} connected",
                    connectionId);

                clientTasks.Add(handleClientAsync(connectionId, client, stoppingToken));
            }
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            startupCompletion.TrySetCanceled(stoppingToken);
            logger.LogInformation(new EventId(1001, "Stopping"), "TCP server is stopping");
        }
        catch (Exception exception)
        {
            startupCompletion.TrySetException(exception);
            throw;
        }
        finally
        {
            listener.Dispose();
            await Task.WhenAll(clientTasks);

            if (BoundEndpoint is not null)
            {
                logger.LogInformation(new EventId(1002, "Stopped"), "TCP server stopped");
            }
        }
    }

    private async Task removeCompletedTasksAsync(List<Task> clientTasks)
    {
        for (int index = clientTasks.Count - 1; index >= 0; index--)
        {
            Task clientTask = clientTasks[index];

            if (!clientTask.IsCompleted)
                continue;

            await clientTask;
            clientTasks.RemoveAt(index);
        }
    }

    /// <summary>
    /// Runs one accepted connection and translates its expected failure modes into privacy-safe
    /// operational events.
    /// </summary>
    /// <param name="connectionId">The process-local correlation identifier.</param>
    /// <param name="client">The accepted socket whose ownership transfers to the connection.</param>
    /// <param name="stoppingToken">Cancels the connection when the host stops.</param>
    /// <returns>A task that completes after the connection has been disposed.</returns>
    private async Task handleClientAsync(long connectionId, Socket client, CancellationToken stoppingToken)
    {
        try
        {
            using ClientConnection connection = connectionFactory.Create(connectionId, client);
            await connection.RunAsync(stoppingToken);
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
        }
        catch (InvalidDataException exception)
        {
            logger.LogWarning(
                new EventId(1102, "InvalidFrame"),
                "Connection {ConnectionId} sent an invalid frame: {Reason}",
                connectionId,
                exception.Message);
        }
        catch (TimeoutException)
        {
            logger.LogWarning(
                new EventId(1103, "FrameTimedOut"),
                "Connection {ConnectionId} exceeded the frame deadline",
                connectionId);
        }
        catch (IOException exception)
        {
            logger.LogDebug(
                new EventId(1104, "IoFailure"),
                "Connection {ConnectionId} ended with an I/O error of type {ErrorType}",
                connectionId,
                exception.GetType().Name);
        }
        catch (SocketException exception)
        {
            logger.LogDebug(
                new EventId(1105, "SocketFailure"),
                "Connection {ConnectionId} ended with socket error {SocketError}",
                connectionId,
                exception.SocketErrorCode);
        }
        catch (Exception exception)
        {
            logger.LogError(
                new EventId(1106, "UnexpectedFailure"),
                exception,
                "Connection {ConnectionId} failed unexpectedly",
                connectionId);
        }
        finally
        {
            logger.LogInformation(
                new EventId(1107, "ConnectionDisconnected"),
                "Connection {ConnectionId} disconnected",
                connectionId);
        }
    }
}
