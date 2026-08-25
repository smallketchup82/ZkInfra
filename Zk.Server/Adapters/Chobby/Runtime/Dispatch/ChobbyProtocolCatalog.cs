using System.Buffers;
using System.Collections.Frozen;
using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using Zk.Server.Adapters.Chobby.Runtime.Connection;
using Zk.Server.Adapters.Chobby.Runtime.Messages;
using Zk.Server.Adapters.Chobby.Runtime.Wire;

namespace Zk.Server.Adapters.Chobby.Runtime.Dispatch;

/// <summary>
/// Stores the complete validated mapping between Chobby commands, wire contracts, and typed
/// adapter entry points.
/// </summary>
/// <remarks>
/// Discovery is bounded to explicitly supplied Neo-owned types. The resulting dictionaries,
/// serializer options, metadata, and invocation delegates are frozen for the process lifetime;
/// untrusted commands can only select an existing catalog entry.
/// </remarks>
internal sealed class ChobbyProtocolCatalog
{
    private static readonly MethodInfo create_client_descriptor_method = typeof(ChobbyProtocolCatalog)
        .GetMethod(nameof(createClientDescriptor), BindingFlags.NonPublic | BindingFlags.Static)!;

    private readonly FrozenDictionary<string, ClientMessageDescriptor> clientMessages;
    private readonly FrozenDictionary<Type, ServerMessageDescriptor> serverMessages;

    private ChobbyProtocolCatalog(
        FrozenDictionary<string, ClientMessageDescriptor> clientMessages,
        FrozenDictionary<Type, ServerMessageDescriptor> serverMessages)
    {
        this.clientMessages = clientMessages;
        this.serverMessages = serverMessages;
    }

    /// <summary>
    /// Discovers and validates one complete catalog before any connection can become ready.
    /// </summary>
    /// <param name="candidateTypes">The finite Neo-owned type set permitted to participate.</param>
    /// <returns>An immutable catalog containing all adopted inbound and outbound contracts.</returns>
    /// <exception cref="InvalidOperationException">
    /// A command, adapter, validator, or direction declaration is malformed, duplicated, or missing.
    /// </exception>
    public static ChobbyProtocolCatalog Create(IEnumerable<Type> candidateTypes)
    {
        ArgumentNullException.ThrowIfNull(candidateTypes);

        Type[] types = candidateTypes
            .Distinct()
            .OrderBy(type => type.FullName, StringComparer.Ordinal)
            .ToArray();
        var clientContracts = new Dictionary<Type, string>();
        var serverContracts = new Dictionary<Type, string>();
        var clientCommands = new Dictionary<string, Type>(StringComparer.Ordinal);
        var serverCommands = new Dictionary<string, Type>(StringComparer.Ordinal);

        foreach (Type type in types)
        {
            if (!isConcrete(type))
                continue;

            bool isClientMessage = typeof(IClientMessage).IsAssignableFrom(type);
            bool isServerMessage = typeof(IServerMessage).IsAssignableFrom(type);

            if (isClientMessage && isServerMessage)
            {
                throw new InvalidOperationException(
                    $"Protocol message {type.Name} cannot represent both wire directions.");
            }

            if (isClientMessage)
                addContract(type, "Client", clientContracts, clientCommands);

            if (isServerMessage)
                addContract(type, "Server", serverContracts, serverCommands);
        }

        Dictionary<Type, Type> adapters = discoverImplementations(
            types,
            typeof(IClientMessageAdapter<>),
            clientContracts,
            "adapter");
        Dictionary<Type, Type> validators = discoverImplementations(
            types,
            typeof(IClientMessageValidator<>),
            clientContracts,
            "validator");

        var clientOptions = new JsonSerializerOptions
        {
            TypeInfoResolver = new DefaultJsonTypeInfoResolver(),
            UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        };
        var serverOptions = new JsonSerializerOptions
        {
            TypeInfoResolver = new DefaultJsonTypeInfoResolver(),
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        };
        var clientDescriptors = new Dictionary<string, ClientMessageDescriptor>(StringComparer.Ordinal);

        foreach ((Type messageType, string command) in clientContracts)
        {
            if (!adapters.ContainsKey(messageType))
            {
                throw new InvalidOperationException(
                    $"Client message {messageType.Name} has no {nameof(IClientMessageAdapter<IClientMessage>)} implementation.");
            }

            ClientMessageDescriptor descriptor = createDescriptor(
                messageType,
                command,
                clientOptions,
                validators.ContainsKey(messageType));
            clientDescriptors.Add(command, descriptor);
        }

        var serverDescriptors = new Dictionary<Type, ServerMessageDescriptor>();

        foreach ((Type messageType, string command) in serverContracts)
        {
            serverDescriptors.Add(
                messageType,
                new ServerMessageDescriptor(
                    messageType,
                    Encoding.ASCII.GetBytes(command),
                    serverOptions.GetTypeInfo(messageType)));
        }

        return new ChobbyProtocolCatalog(
            clientDescriptors.ToFrozenDictionary(StringComparer.Ordinal),
            serverDescriptors.ToFrozenDictionary());
    }

    /// <summary>
    /// Looks up an inbound descriptor by the validated command extracted from one frame.
    /// </summary>
    public bool TryGetClientMessage(
        string command,
        out ClientMessageDescriptor descriptor) =>
        clientMessages.TryGetValue(command, out descriptor!);

    /// <summary>
    /// Gets the validated outbound descriptor for the concrete message type.
    /// </summary>
    /// <param name="messageType">The trusted adapter-created message type.</param>
    /// <returns>The frozen serialization descriptor.</returns>
    /// <exception cref="NotSupportedException">The type was not discovered before readiness.</exception>
    public ServerMessageDescriptor GetServerMessage(Type messageType)
    {
        ArgumentNullException.ThrowIfNull(messageType);

        if (serverMessages.TryGetValue(messageType, out ServerMessageDescriptor? descriptor))
            return descriptor;

        throw new NotSupportedException(
            $"Server message type {messageType.Name} is not registered in the Chobby protocol catalog.");
    }

    private static Dictionary<Type, Type> discoverImplementations(
        IEnumerable<Type> types,
        Type openContract,
        IReadOnlyDictionary<Type, string> messages,
        string role)
    {
        var implementations = new Dictionary<Type, Type>();

        foreach (Type implementationType in types)
        {
            if (!isConcrete(implementationType))
                continue;

            foreach (Type serviceType in implementationType.GetInterfaces())
            {
                if (!serviceType.IsGenericType ||
                    serviceType.GetGenericTypeDefinition() != openContract)
                {
                    continue;
                }

                Type messageType = serviceType.GenericTypeArguments[0];

                if (!messages.ContainsKey(messageType))
                {
                    throw new InvalidOperationException(
                        $"Protocol {role} {implementationType.Name} targets undiscovered client message {messageType.Name}.");
                }

                if (implementations.TryAdd(messageType, implementationType))
                    continue;

                throw new InvalidOperationException(
                    $"Client message {messageType.Name} has multiple protocol {role}s: " +
                    $"{implementations[messageType].Name} and {implementationType.Name}.");
            }
        }

        return implementations;
    }

    private static void addContract(
        Type messageType,
        string direction,
        IDictionary<Type, string> contracts,
        IDictionary<string, Type> commands)
    {
        ProtocolCommandAttribute? attribute =
            messageType.GetCustomAttribute<ProtocolCommandAttribute>(inherit: false);

        if (attribute is null)
        {
            throw new InvalidOperationException(
                $"{direction} message type {messageType.Name} has no protocol command.");
        }

        validateCommand(attribute.Command, messageType);

        if (!commands.TryAdd(attribute.Command, messageType))
        {
            throw new InvalidOperationException(
                $"Protocol command {attribute.Command} is declared by both " +
                $"{commands[attribute.Command].Name} and {messageType.Name} in the {direction.ToLowerInvariant()} direction.");
        }

        contracts.Add(messageType, attribute.Command);
    }

    private static ClientMessageDescriptor createDescriptor(
        Type messageType,
        string command,
        JsonSerializerOptions serializerOptions,
        bool hasValidator)
    {
        return (ClientMessageDescriptor)create_client_descriptor_method
            .MakeGenericMethod(messageType)
            .Invoke(null, [command, serializerOptions, hasValidator])!;
    }

    private static ClientMessageDescriptor createClientDescriptor<TMessage>(
        string command,
        JsonSerializerOptions serializerOptions,
        bool hasValidator)
        where TMessage : IClientMessage
    {
        return new ClientMessageDescriptor(
            command,
            serializerOptions.GetTypeInfo(typeof(TMessage)),
            hasValidator
                ? static (services, message) =>
                    services.GetRequiredService<IClientMessageValidator<TMessage>>()
                        .IsValid((TMessage)message)
                : null,
            static (services, message, context, cancellationToken) =>
                services.GetRequiredService<IClientMessageAdapter<TMessage>>()
                    .AdaptAsync((TMessage)message, context, cancellationToken));
    }

    private static void validateCommand(string command, Type messageType)
    {
        if (string.IsNullOrEmpty(command) || command.Length > ClientMessageParser.MAX_COMMAND_LENGTH)
        {
            throw new InvalidOperationException(
                $"Protocol command on {messageType.Name} must contain between 1 and " +
                $"{ClientMessageParser.MAX_COMMAND_LENGTH} ASCII characters.");
        }

        if (!isAsciiLetter(command[0]))
        {
            throw new InvalidOperationException(
                $"Protocol command on {messageType.Name} must begin with an ASCII letter.");
        }

        for (int index = 1; index < command.Length; index++)
        {
            char value = command[index];

            if (!isAsciiLetter(value) && !isAsciiDigit(value))
            {
                throw new InvalidOperationException(
                    $"Protocol command on {messageType.Name} may contain only ASCII letters and digits.");
            }
        }
    }

    private static bool isConcrete(Type type) => !type.IsAbstract && !type.IsInterface;

    private static bool isAsciiLetter(char value) =>
        value is >= 'A' and <= 'Z' or >= 'a' and <= 'z';

    private static bool isAsciiDigit(char value) => value is >= '0' and <= '9';
}

/// <summary>
/// Caches strict JSON metadata and typed validation/invocation delegates for one inbound command.
/// </summary>
internal sealed class ClientMessageDescriptor
{
    private readonly JsonTypeInfo jsonTypeInfo;
    private readonly Func<IServiceProvider, IClientMessage, bool>? validate;
    private readonly Func<IServiceProvider, IClientMessage, ClientMessageContext, CancellationToken, ValueTask> adapt;

    public ClientMessageDescriptor(
        string command,
        JsonTypeInfo jsonTypeInfo,
        Func<IServiceProvider, IClientMessage, bool>? validate,
        Func<IServiceProvider, IClientMessage, ClientMessageContext, CancellationToken, ValueTask> adapt)
    {
        Command = command;
        this.jsonTypeInfo = jsonTypeInfo;
        this.validate = validate;
        this.adapt = adapt;
    }

    /// <summary>
    /// Gets the exact command used for diagnostics and sanitized contract failures.
    /// </summary>
    public string Command { get; }

    /// <summary>
    /// Deserializes one strict JSON object without exposing payload bytes to its feature adapter.
    /// </summary>
    public IClientMessage Deserialize(ReadOnlySequence<byte> payload)
    {
        try
        {
            var reader = new Utf8JsonReader(payload, isFinalBlock: true, state: default);

            if (!reader.Read() || reader.TokenType != JsonTokenType.StartObject)
                throw createInvalidPayloadException();

            var message = JsonSerializer.Deserialize(ref reader, jsonTypeInfo) as IClientMessage;

            if (message is null || reader.Read())
                throw createInvalidPayloadException();

            return message;
        }
        catch (JsonException exception)
        {
            throw createInvalidPayloadException(exception);
        }
        catch (NotSupportedException exception)
        {
            throw createInvalidPayloadException(exception);
        }
    }

    /// <summary>
    /// Runs optional structural validation and invokes the typed adapter resolved from one message
    /// scope.
    /// </summary>
    public ValueTask InvokeAsync(
        IServiceProvider services,
        IClientMessage message,
        ClientMessageContext context,
        CancellationToken cancellationToken)
    {
        if (validate is not null && !validate(services, message))
            throw createInvalidPayloadException();

        return adapt(services, message, context, cancellationToken);
    }

    private InvalidDataException createInvalidPayloadException(Exception? innerException = null) =>
        new($"The {Command} payload does not match Neo's adopted client contract.", innerException);
}

/// <summary>
/// Caches the exact command bytes and JSON metadata for one outbound wire-contract type.
/// </summary>
internal sealed record ServerMessageDescriptor(
    Type MessageType,
    byte[] CommandBytes,
    JsonTypeInfo JsonTypeInfo);
