using System.Buffers;
using System.Text;
using Zk.Server.Adapters.Chobby.Runtime;
using Zk.Server.Adapters.Chobby.Runtime.Wire;

namespace Zk.Server.Tests.Adapters.Chobby.Runtime;

/// <summary>
/// Verifies the bounded structural boundary between transport frames and Chobby command dispatch.
/// </summary>
[TestFixture]
public sealed class ClientMessageParserTests
{
    [Test]
    public void Valid_command_and_unmaterialized_payload_are_separated()
    {
        ReadOnlySequence<byte> bytes = createSequence("Login {\"Name\":\"Player\"}");

        ParsedClientFrame frame = ClientMessageParser.Parse(bytes);

        Assert.Multiple(() =>
        {
            Assert.That(frame.Command, Is.EqualTo("Login"));
            Assert.That(Encoding.UTF8.GetString(frame.Payload),
                Is.EqualTo("{\"Name\":\"Player\"}"));
            Assert.That(frame.FrameLength, Is.EqualTo(bytes.Length));
        });
    }

    [Test]
    public void Json_is_not_materialized_at_the_framing_boundary()
    {
        ParsedClientFrame frame = ClientMessageParser.Parse(createSequence("Unknown not-json"));

        Assert.That(Encoding.UTF8.GetString(frame.Payload), Is.EqualTo("not-json"));
    }

    [TestCase("")]
    [TestCase("Login")]
    [TestCase(" Login {}")]
    [TestCase("1Login {}")]
    [TestCase("Log-in {}")]
    [TestCase("Login ")]
    public void Malformed_frame_shape_is_rejected(string text)
    {
        Assert.That(
            () => ClientMessageParser.Parse(createSequence(text)),
            Throws.InstanceOf<InvalidDataException>());
    }

    [Test]
    public void Command_above_absolute_length_is_rejected()
    {
        string text = new string('A', ClientMessageParser.MAX_COMMAND_LENGTH + 1) + " {}";

        Assert.That(
            () => ClientMessageParser.Parse(createSequence(text)),
            Throws.InstanceOf<InvalidDataException>());
    }

    private static ReadOnlySequence<byte> createSequence(string value) =>
        new(Encoding.UTF8.GetBytes(value));
}
