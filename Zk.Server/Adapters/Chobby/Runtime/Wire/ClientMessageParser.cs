using System.Buffers;
using System.Text;

namespace Zk.Server.Adapters.Chobby.Runtime.Wire;

/// <summary>
/// Separates one complete Chobby frame into its bounded ASCII command and JSON payload bytes.
/// </summary>
/// <remarks>
/// Typed dispatch owns JSON materialization so adopted messages are not parsed twice. Unsupported
/// commands receive an equivalent structural JSON check before their policy is applied.
/// </remarks>
internal static class ClientMessageParser
{
    internal const int MAX_COMMAND_LENGTH = 64;

    /// <summary>
    /// Parses one complete frame while retaining its payload in connection-owned pooled memory.
    /// </summary>
    /// <param name="frame">The complete frame excluding its newline delimiter.</param>
    /// <returns>The validated command and remaining payload slice.</returns>
    /// <exception cref="InvalidDataException">The command/payload frame shape is invalid.</exception>
    public static ParsedClientFrame Parse(ReadOnlySequence<byte> frame)
    {
        if (frame.IsEmpty)
            throw new InvalidDataException("An empty protocol frame is not valid.");

        SequencePosition? separatorPosition = frame.PositionOf((byte)' ');

        if (separatorPosition is null)
            throw new InvalidDataException("A protocol frame must contain a command and JSON payload.");

        ReadOnlySequence<byte> commandBytes = frame.Slice(0, separatorPosition.Value);
        ReadOnlySequence<byte> payload = frame.Slice(frame.GetPosition(1, separatorPosition.Value));

        if (commandBytes.IsEmpty || commandBytes.Length > MAX_COMMAND_LENGTH)
        {
            throw new InvalidDataException(
                $"A protocol command must contain between 1 and {MAX_COMMAND_LENGTH} bytes.");
        }

        if (payload.IsEmpty)
            throw new InvalidDataException("A protocol frame must contain a JSON payload.");

        Span<byte> commandBuffer = stackalloc byte[(int)commandBytes.Length];
        commandBytes.CopyTo(commandBuffer);
        validateCommand(commandBuffer);

        return new ParsedClientFrame(
            Encoding.ASCII.GetString(commandBuffer),
            payload,
            frame.Length);
    }

    private static void validateCommand(ReadOnlySpan<byte> command)
    {
        if (!isAsciiLetter(command[0]))
            throw new InvalidDataException("A protocol command must begin with an ASCII letter.");

        for (int index = 1; index < command.Length; index++)
        {
            byte value = command[index];

            if (!isAsciiLetter(value) && !isAsciiDigit(value))
            {
                throw new InvalidDataException(
                    "A protocol command may contain only ASCII letters and digits.");
            }
        }
    }

    private static bool isAsciiLetter(byte value) =>
        value is >= (byte)'A' and <= (byte)'Z' or >= (byte)'a' and <= (byte)'z';

    private static bool isAsciiDigit(byte value) => value is >= (byte)'0' and <= (byte)'9';
}
