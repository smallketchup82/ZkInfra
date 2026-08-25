using System.Text.Json;
using Zk.Server.Adapters.Chobby.Runtime.Dispatch;
using Zk.Server.Adapters.Chobby.Runtime.Messages;

namespace Zk.Server.Adapters.Chobby.Runtime.Wire;

/// <summary>
/// Serializes registered server messages into exact bounded Chobby wire frames.
/// </summary>
/// <remarks>
/// All type, command, and JSON metadata comes from the DI-owned immutable catalog. Serialization
/// never performs feature discovery or mutates process-global caches.
/// </remarks>
internal sealed class ServerMessageSerializer
{
    private readonly ChobbyProtocolCatalog catalog;

    public ServerMessageSerializer(ChobbyProtocolCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        this.catalog = catalog;
    }

    /// <summary>
    /// Serializes one typed message as <c>Command JSON\n</c> without an intermediate plaintext string.
    /// </summary>
    /// <param name="message">The adopted server message to serialize.</param>
    /// <param name="maxFrameLength">The largest wire frame excluding its newline delimiter.</param>
    /// <returns>An exact UTF-8 wire frame including its newline delimiter.</returns>
    /// <exception cref="InvalidDataException">The serialized frame exceeds its absolute limit.</exception>
    /// <exception cref="NotSupportedException">The message type is absent from the frozen catalog.</exception>
    public byte[] Serialize(IServerMessage message, int maxFrameLength)
    {
        ArgumentNullException.ThrowIfNull(message);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maxFrameLength);

        ServerMessageDescriptor descriptor = catalog.GetServerMessage(message.GetType());
        byte[] json = JsonSerializer.SerializeToUtf8Bytes(message, descriptor.JsonTypeInfo);

        return composeFrame(descriptor.CommandBytes, json, maxFrameLength);
    }

    private static byte[] composeFrame(
        ReadOnlySpan<byte> command,
        ReadOnlySpan<byte> json,
        int maxFrameLength)
    {
        int frameLength = checked(command.Length + 1 + json.Length);

        if (frameLength > maxFrameLength)
        {
            throw new InvalidDataException(
                $"Outbound frame length {frameLength} exceeds the {maxFrameLength}-byte limit.");
        }

        byte[] frame = GC.AllocateUninitializedArray<byte>(frameLength + 1);
        Span<byte> destination = frame;

        command.CopyTo(destination);
        destination[command.Length] = (byte)' ';
        json.CopyTo(destination[(command.Length + 1)..]);
        destination[frameLength] = (byte)'\n';

        return frame;
    }
}
