using System.Buffers;
using System.IO.Pipelines;
using System.Net.Sockets;
using System.Threading.Channels;

namespace Zk.Server.Networking.Tcp;

/// <summary>
/// Exclusively owns one accepted socket and its bounded inbound and outbound message pipelines.
/// </summary>
/// <remarks>
/// A connection can run only once. It configures and disposes the socket, recognizes newline
/// frames, delegates their meaning to one protocol session, and flushes a bounded FIFO of complete
/// serialized frames on one writer so concurrent producers never write to the socket directly.
/// </remarks>
internal sealed class ClientConnection : IConnectionFrameSender, IDisposable
{
    internal const int OUTBOUND_QUEUE_CAPACITY = 8;

    private readonly long connectionId;
    private readonly Socket socket;
    private readonly int maxFrameLength;
    private readonly TimeSpan frameTimeout;
    private readonly IClientProtocolSession protocolSession;
    private readonly Channel<ReadOnlyMemory<byte>> outboundFrames;
    private int hasStarted;
    private int isClosed;

    /// <summary>
    /// Creates a connection owner without starting network processing.
    /// </summary>
    /// <param name="connectionId">The process-local identifier used in safe diagnostics.</param>
    /// <param name="socket">The accepted socket whose ownership transfers to this connection.</param>
    /// <param name="maxFrameLength">The largest accepted frame, excluding its delimiter.</param>
    /// <param name="frameTimeout">The deadline for completing and processing a frame.</param>
    /// <param name="protocol">Creates the selected-client protocol session for this connection.</param>
    public ClientConnection(
        long connectionId,
        Socket socket,
        int maxFrameLength,
        TimeSpan frameTimeout,
        IClientProtocol protocol)
    {
        ArgumentNullException.ThrowIfNull(socket);
        ArgumentNullException.ThrowIfNull(protocol);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maxFrameLength);
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(frameTimeout, TimeSpan.Zero);

        this.connectionId = connectionId;
        this.socket = socket;
        this.maxFrameLength = maxFrameLength;
        this.frameTimeout = frameTimeout;
        outboundFrames = Channel.CreateBounded<ReadOnlyMemory<byte>>(
            new BoundedChannelOptions(OUTBOUND_QUEUE_CAPACITY)
            {
                AllowSynchronousContinuations = false,
                FullMode = BoundedChannelFullMode.Wait,
                SingleReader = true,
                SingleWriter = false,
            });
        protocolSession = protocol.CreateSession(this, maxFrameLength)
            ?? throw new InvalidOperationException("The configured client protocol returned no session.");
    }

    /// <inheritdoc />
    public long ConnectionId => connectionId;

    /// <inheritdoc />
    public async ValueTask SendFrameAsync(
        ReadOnlyMemory<byte> frame,
        CancellationToken cancellationToken = default)
    {
        if (frame.IsEmpty)
            throw new ArgumentException("An outbound frame cannot be empty.", nameof(frame));

        if (frame.Span[^1] != (byte)'\n')
            throw new InvalidDataException("An outbound frame must end with its LF delimiter.");

        if (frame.Length - 1 > maxFrameLength)
        {
            throw new InvalidDataException(
                $"Outbound frame length {frame.Length - 1} exceeds the {maxFrameLength}-byte limit.");
        }

        if (Volatile.Read(ref isClosed) != 0)
            throw new InvalidOperationException($"Connection {connectionId} is closed.");

        try
        {
            await outboundFrames.Writer.WriteAsync(frame, cancellationToken);
        }
        catch (ChannelClosedException exception)
        {
            throw new InvalidOperationException(
                $"Connection {connectionId} no longer accepts outbound frames.",
                exception);
        }
    }

    /// <summary>
    /// Configures the socket and processes messages until the peer closes, the host cancels, or a
    /// framing, parsing, dispatch, or transmission rule fails.
    /// </summary>
    /// <param name="cancellationToken">Cancels pending network operations.</param>
    /// <returns>A task representing the connection's complete processing lifetime.</returns>
    /// <exception cref="InvalidOperationException">The connection has already been started.</exception>
    /// <exception cref="InvalidDataException">The peer sends invalid protocol input.</exception>
    /// <exception cref="TimeoutException">No complete frame is processed before the deadline.</exception>
    public async Task RunAsync(CancellationToken cancellationToken)
    {
        if (Interlocked.Exchange(ref hasStarted, 1) != 0)
            throw new InvalidOperationException("A client connection can only be run once.");

        if (Volatile.Read(ref isClosed) != 0)
            throw new ObjectDisposedException(nameof(ClientConnection));

        socket.NoDelay = true;
        socket.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.KeepAlive, true);

        await using var stream = new NetworkStream(socket, ownsSocket: false);

        var input = PipeReader.Create(
            stream,
            new StreamPipeReaderOptions(
                bufferSize: 4096,
                minimumReadSize: 512,
                leaveOpen: true,
                useZeroByteReads: true));

        var output = PipeWriter.Create(
            stream,
            new StreamPipeWriterOptions(
                minimumBufferSize: 512,
                leaveOpen: true));

        Exception? completionError = null;
        Task? inboundTask = null;
        Task? outboundTask = null;

        using var connectionLifetime =
            CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        using var frameDeadline =
            CancellationTokenSource.CreateLinkedTokenSource(connectionLifetime.Token);

        try
        {
            outboundTask = processOutboundMessagesAsync(output, connectionLifetime.Token);
            await protocolSession.InitializeAsync(connectionLifetime.Token);
            frameDeadline.CancelAfter(frameTimeout);
            inboundTask = processFramesAsync(input, frameDeadline);
            Task completedTask = await Task.WhenAny(inboundTask, outboundTask);

            if (completedTask == inboundTask)
            {
                await inboundTask;
                outboundFrames.Writer.TryComplete();
                await outboundTask;
            }
            else
            {
                await outboundTask;
                await connectionLifetime.CancelAsync();

                try
                {
                    await inboundTask;
                }
                catch (OperationCanceledException) when (connectionLifetime.IsCancellationRequested)
                {
                }
            }
        }
        catch (OperationCanceledException exception)
            when (!connectionLifetime.IsCancellationRequested && frameDeadline.IsCancellationRequested)
        {
            var timeoutException = new TimeoutException(
                $"No complete frame was processed within {frameTimeout}.",
                exception);
            completionError = timeoutException;
            throw timeoutException;
        }
        catch (Exception exception)
        {
            completionError = exception;
            throw;
        }
        finally
        {
            Interlocked.Exchange(ref isClosed, 1);
            outboundFrames.Writer.TryComplete(completionError);
            await connectionLifetime.CancelAsync();
            await observeCompletionAsync(inboundTask);
            await observeCompletionAsync(outboundTask);
            await input.CompleteAsync(completionError);
            await output.CompleteAsync(completionError);
        }
    }

    /// <summary>
    /// Advances the input pipeline without assuming socket reads align with frames and dispatches
    /// each complete message before releasing its pooled bytes.
    /// </summary>
    /// <param name="input">The pooled pipeline reading from the connection.</param>
    /// <param name="frameDeadline">The resettable deadline shared by frame reads and handling.</param>
    /// <returns>A task that completes when the input side closes.</returns>
    private async Task processFramesAsync(
        PipeReader input,
        CancellationTokenSource frameDeadline)
    {
        CancellationToken cancellationToken = frameDeadline.Token;

        while (true)
        {
            ReadResult result = await input.ReadAsync(cancellationToken);
            ReadOnlySequence<byte> buffer = result.Buffer;

            try
            {
                if (result.IsCanceled)
                    throw new OperationCanceledException(cancellationToken);

                while (tryReadFrame(ref buffer, out ReadOnlySequence<byte> frame))
                {
                    ensureFrameIsWithinLimit(frame);
                    await protocolSession.ProcessFrameAsync(frame, cancellationToken);
                    frameDeadline.CancelAfter(frameTimeout);
                }

                ensureFrameIsWithinLimit(buffer);

                if (!result.IsCompleted)
                    continue;

                if (!buffer.IsEmpty)
                {
                    throw new InvalidDataException(
                        $"Connection {connectionId} ended with an incomplete frame.");
                }

                return;
            }
            finally
            {
                input.AdvanceTo(buffer.Start, buffer.End);
            }
        }
    }

    /// <summary>
    /// Writes queued complete frames on one writer, batches immediately available frames, and
    /// applies socket backpressure by awaiting each pipeline flush.
    /// </summary>
    /// <param name="output">The sole pipeline writer for this connection.</param>
    /// <param name="cancellationToken">Cancels transmission when the connection ends.</param>
    /// <returns>A task representing the outbound side of the connection.</returns>
    private async Task processOutboundMessagesAsync(
        PipeWriter output,
        CancellationToken cancellationToken)
    {
        ChannelReader<ReadOnlyMemory<byte>> reader = outboundFrames.Reader;

        while (await reader.WaitToReadAsync(cancellationToken))
        {
            bool wroteFrame = false;

            while (reader.TryRead(out ReadOnlyMemory<byte> frame))
            {
                output.Write(frame.Span);
                wroteFrame = true;
            }

            if (!wroteFrame)
                continue;

            FlushResult result = await output.FlushAsync(cancellationToken);

            if (result.IsCanceled)
                throw new OperationCanceledException(cancellationToken);

            if (result.IsCompleted)
                return;
        }
    }

    private static async Task observeCompletionAsync(Task? task)
    {
        if (task is null)
            return;

        try
        {
            await task;
        }
        catch
        {
        }
    }

    private static bool tryReadFrame(
        ref ReadOnlySequence<byte> buffer,
        out ReadOnlySequence<byte> frame)
    {
        var reader = new SequenceReader<byte>(buffer);

        if (!reader.TryReadTo(out frame, (byte)'\n', advancePastDelimiter: true))
            return false;

        buffer = buffer.Slice(reader.Position);
        return true;
    }

    private void ensureFrameIsWithinLimit(ReadOnlySequence<byte> frame)
    {
        if (frame.Length <= maxFrameLength)
            return;

        throw new InvalidDataException(
            $"Connection {connectionId} exceeded the {maxFrameLength}-byte frame limit.");
    }

    /// <summary>
    /// Stops accepting outbound messages and releases the accepted socket owned by this connection.
    /// </summary>
    public void Dispose()
    {
        Interlocked.Exchange(ref isClosed, 1);
        outboundFrames.Writer.TryComplete();
        socket.Dispose();
    }
}
