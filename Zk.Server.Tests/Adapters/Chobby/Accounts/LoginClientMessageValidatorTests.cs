using Zk.Server.Adapters.Chobby.Accounts;

namespace Zk.Server.Tests.Adapters.Chobby.Accounts;

/// <summary>
/// Verifies transport-only Login rules independently from JSON and account business behaviour.
/// </summary>
[TestFixture]
public sealed class LoginClientMessageValidatorTests
{
    private readonly LoginClientMessageValidator validator = new();

    [Test]
    public void Password_login_shape_is_valid()
    {
        Assert.That(validator.IsValid(createValidMessage()), Is.True);
    }

    [Test]
    public void Steam_ticket_can_replace_password_hash()
    {
        LoginClientMessage message = createValidMessage(
            passwordHash: null,
            steamAuthToken: "sample-ticket");

        Assert.That(validator.IsValid(message), Is.True);
    }

    [TestCase(null, "install", "test", "user", 1, "hash", null)]
    [TestCase("", "install", "test", "user", 1, "hash", null)]
    [TestCase("Chobby", "", "test", "user", 1, "hash", null)]
    [TestCase("Chobby", "install", "", "user", 1, "hash", null)]
    [TestCase("Chobby", "install", "test", "", 1, "hash", null)]
    [TestCase("Chobby", "install", "test", "user", 2, "hash", null)]
    [TestCase("Chobby", "install", "test", "user", 1, "", null)]
    [TestCase("Chobby", "install", "test", "user", 1, null, " ")]
    public void Invalid_structural_values_are_rejected(
        string? lobbyVersion,
        string installId,
        string name,
        string userId,
        int clientType,
        string? passwordHash,
        string? steamAuthToken)
    {
        LoginClientMessage message = createValidMessage(
            lobbyVersion,
            installId,
            name,
            userId,
            clientType,
            passwordHash,
            steamAuthToken);

        Assert.That(validator.IsValid(message), Is.False);
    }

    [Test]
    public void Missing_dlc_collection_is_rejected()
    {
        var message = new LoginClientMessage
        {
            LobbyVersion = "Chobby",
            InstallId = "install",
            Name = "test",
            Dlc = null!,
            UserId = "user",
            ClientType = 1,
            PasswordHash = "hash",
        };

        Assert.That(validator.IsValid(message), Is.False);
    }

    private static LoginClientMessage createValidMessage(
        string? lobbyVersion = "Chobby",
        string installId = "install",
        string name = "test",
        string userId = "user",
        int clientType = 1,
        string? passwordHash = "hash",
        string? steamAuthToken = null) =>
        new()
        {
            LobbyVersion = lobbyVersion!,
            InstallId = installId,
            Name = name,
            Dlc = [],
            UserId = userId,
            ClientType = clientType,
            PasswordHash = passwordHash,
            SteamAuthToken = steamAuthToken,
        };
}
