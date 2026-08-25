namespace Zk.Core.Accounts.Domain;

public sealed class Account
{
    public AccountId Id { get; private set; }

    public string Name { get; private set; }

    public string? Email { get; private set; }

    // This password will be hashed. I'm not sure how to properly store a hash yet, and what type this field needs, so I've set it to string for now.
    public string Password { get; private set; }

    public AccountState State { get; private set; } = AccountState.Active;
    public AccountPresence Presence { get; private set; } = AccountPresence.Offline;

    public Account(string name, string password, string? email = null)
    {
        Id = AccountId.New();
        Name = name;
        Email = email;
        Password = password;
    }
}