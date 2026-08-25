using System.Buffers;

namespace Zk.Server.Adapters.Chobby.Runtime.Wire;

/// <summary>
/// References the validated command and unmaterialized JSON payload of one Chobby frame.
/// </summary>
/// <remarks>
/// Payload bytes remain owned by the connection's pooled input pipeline. Dispatch must deserialize
/// them completely before returning, and no adapter may retain this value.
/// </remarks>
internal readonly record struct ParsedClientFrame(
    string Command,
    ReadOnlySequence<byte> Payload,
    long FrameLength);
