using Zk.Server.Adapters.Chobby.Runtime;
using Zk.Server.Adapters.Chobby.Runtime.Connection;
using Zk.Server.Adapters.Chobby.Runtime.Dispatch;
using Zk.Server.Adapters.Chobby.Runtime.Messages;

namespace Zk.Server.Tests.Adapters.Chobby.Runtime;

/// <summary>
/// Verifies bounded startup discovery, directionality, and fail-fast catalog invariants.
/// </summary>
[TestFixture]
public sealed class ChobbyProtocolCatalogTests
{
    [Test]
    public void Attributed_client_and_adapter_are_discovered_without_a_central_branch()
    {
        ChobbyProtocolCatalog catalog = ChobbyProtocolCatalog.Create(
            [typeof(ExampleClientMessage), typeof(ExampleClientMessageAdapter)]);

        bool found = catalog.TryGetClientMessage("Example", out ClientMessageDescriptor? descriptor);

        Assert.Multiple(() =>
        {
            Assert.That(found, Is.True);
            Assert.That(descriptor.Command, Is.EqualTo("Example"));
        });
    }

    [Test]
    public void Client_and_server_directions_may_use_the_same_command()
    {
        ChobbyProtocolCatalog catalog = ChobbyProtocolCatalog.Create(
            [
                typeof(ExampleClientMessage),
                typeof(ExampleClientMessageAdapter),
                typeof(ExampleServerMessage),
            ]);

        Assert.Multiple(() =>
        {
            Assert.That(catalog.TryGetClientMessage("Example", out _), Is.True);
            Assert.That(
                catalog.GetServerMessage(typeof(ExampleServerMessage)).MessageType,
                Is.EqualTo(typeof(ExampleServerMessage)));
        });
    }

    [Test]
    public void Duplicate_client_commands_are_rejected_before_readiness()
    {
        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(() =>
            ChobbyProtocolCatalog.Create(
                [typeof(FirstDuplicateClientMessage), typeof(SecondDuplicateClientMessage)]))!;

        Assert.That(exception.Message, Does.Contain("declared by both"));
    }

    [Test]
    public void Duplicate_server_commands_are_rejected_before_readiness()
    {
        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(() =>
            ChobbyProtocolCatalog.Create(
                [typeof(FirstDuplicateServerMessage), typeof(SecondDuplicateServerMessage)]))!;

        Assert.That(exception.Message, Does.Contain("declared by both"));
    }

    [Test]
    public void Client_message_without_an_adapter_is_rejected_before_readiness()
    {
        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(() =>
            ChobbyProtocolCatalog.Create([typeof(ExampleClientMessage)]))!;

        Assert.That(exception.Message, Does.Contain("has no"));
    }

    [Test]
    public void Multiple_adapters_for_one_client_message_are_rejected_before_readiness()
    {
        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(() =>
            ChobbyProtocolCatalog.Create(
                [
                    typeof(ExampleClientMessage),
                    typeof(ExampleClientMessageAdapter),
                    typeof(SecondExampleClientMessageAdapter),
                ]))!;

        Assert.That(exception.Message, Does.Contain("multiple protocol adapters"));
    }

    [Test]
    public void Adapter_for_an_undiscovered_message_is_rejected_before_readiness()
    {
        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(() =>
            ChobbyProtocolCatalog.Create([typeof(UndiscoveredClientMessageAdapter)]))!;

        Assert.That(exception.Message, Does.Contain("targets undiscovered"));
    }

    [Test]
    public void Multiple_validators_for_one_client_message_are_rejected_before_readiness()
    {
        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(() =>
            ChobbyProtocolCatalog.Create(
                [
                    typeof(ExampleClientMessage),
                    typeof(ExampleClientMessageAdapter),
                    typeof(ExampleClientMessageValidator),
                    typeof(SecondExampleClientMessageValidator),
                ]))!;

        Assert.That(exception.Message, Does.Contain("multiple protocol validators"));
    }

    [Test]
    public void Missing_message_command_is_rejected_before_readiness()
    {
        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(() =>
            ChobbyProtocolCatalog.Create([typeof(MissingCommandServerMessage)]))!;

        Assert.That(exception.Message, Does.Contain("has no protocol command"));
    }

    [Test]
    public void Malformed_message_command_is_rejected_before_readiness()
    {
        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(() =>
            ChobbyProtocolCatalog.Create([typeof(MalformedCommandServerMessage)]))!;

        Assert.That(exception.Message, Does.Contain("ASCII letters and digits"));
    }

    [Test]
    public void Message_cannot_serve_both_wire_directions()
    {
        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(() =>
            ChobbyProtocolCatalog.Create([typeof(AmbiguousMessage)]))!;

        Assert.That(exception.Message, Does.Contain("both wire directions"));
    }

    /// <summary>
    /// Supplies one valid inbound contract for catalog and direction tests.
    /// </summary>
    [ProtocolCommand("Example")]
    private sealed record ExampleClientMessage : IClientMessage;

    /// <summary>
    /// Supplies one valid outbound contract whose command intentionally matches the inbound sample.
    /// </summary>
    [ProtocolCommand("Example")]
    private sealed record ExampleServerMessage : IServerMessage;

    /// <summary>
    /// Supplies the sole valid adapter for the example inbound contract.
    /// </summary>
    private sealed class ExampleClientMessageAdapter : IClientMessageAdapter<ExampleClientMessage>
    {
        public ValueTask AdaptAsync(
            ExampleClientMessage message,
            ClientMessageContext context,
            CancellationToken cancellationToken) => ValueTask.CompletedTask;
    }

    /// <summary>
    /// Creates a deliberate second adapter for duplicate-registration validation.
    /// </summary>
    private sealed class SecondExampleClientMessageAdapter :
        IClientMessageAdapter<ExampleClientMessage>
    {
        public ValueTask AdaptAsync(
            ExampleClientMessage message,
            ClientMessageContext context,
            CancellationToken cancellationToken) => ValueTask.CompletedTask;
    }

    /// <summary>
    /// Supplies one pure example validator for catalog discovery.
    /// </summary>
    private sealed class ExampleClientMessageValidator :
        IClientMessageValidator<ExampleClientMessage>
    {
        public bool IsValid(ExampleClientMessage message) => true;
    }

    /// <summary>
    /// Creates a deliberate second validator for duplicate-registration validation.
    /// </summary>
    private sealed class SecondExampleClientMessageValidator :
        IClientMessageValidator<ExampleClientMessage>
    {
        public bool IsValid(ExampleClientMessage message) => true;
    }

    /// <summary>
    /// Supplies the first of two conflicting inbound commands.
    /// </summary>
    [ProtocolCommand("Duplicate")]
    private sealed record FirstDuplicateClientMessage : IClientMessage;

    /// <summary>
    /// Supplies the second of two conflicting inbound commands.
    /// </summary>
    [ProtocolCommand("Duplicate")]
    private sealed record SecondDuplicateClientMessage : IClientMessage;

    /// <summary>
    /// Supplies the first of two conflicting outbound commands.
    /// </summary>
    [ProtocolCommand("Duplicate")]
    private sealed record FirstDuplicateServerMessage : IServerMessage;

    /// <summary>
    /// Supplies the second of two conflicting outbound commands.
    /// </summary>
    [ProtocolCommand("Duplicate")]
    private sealed record SecondDuplicateServerMessage : IServerMessage;

    /// <summary>
    /// Represents a client contract intentionally omitted from the discovery type set.
    /// </summary>
    [ProtocolCommand("Undiscovered")]
    private sealed record UndiscoveredClientMessage : IClientMessage;

    /// <summary>
    /// Targets a client contract not present in the bounded discovery type set.
    /// </summary>
    private sealed class UndiscoveredClientMessageAdapter :
        IClientMessageAdapter<UndiscoveredClientMessage>
    {
        public ValueTask AdaptAsync(
            UndiscoveredClientMessage message,
            ClientMessageContext context,
            CancellationToken cancellationToken) => ValueTask.CompletedTask;
    }

    /// <summary>
    /// Omits its required command to exercise fail-fast startup validation.
    /// </summary>
    private sealed record MissingCommandServerMessage : IServerMessage;

    /// <summary>
    /// Uses punctuation forbidden by the selected client's command grammar.
    /// </summary>
    [ProtocolCommand("Malformed-Command")]
    private sealed record MalformedCommandServerMessage : IServerMessage;

    /// <summary>
    /// Deliberately claims both wire directions to exercise the direction invariant.
    /// </summary>
    [ProtocolCommand("Ambiguous")]
    private sealed record AmbiguousMessage : IClientMessage, IServerMessage;
}
