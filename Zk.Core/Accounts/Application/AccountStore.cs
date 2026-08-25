using System.Collections.Concurrent;
using Zk.Core.Accounts.Domain;

namespace Zk.Core.Accounts.Application;

public sealed class AccountStore
{
    private readonly ConcurrentDictionary<string, Account> accountsByName =
        new(StringComparer.Ordinal);

    /// <summary>
    /// Adds an account unless its name is already present.
    /// </summary>
    public bool TryAdd(Account account)
    {
        ArgumentNullException.ThrowIfNull(account);
        return accountsByName.TryAdd(account.Name, account);
    }

    /// <summary>
    /// Finds an account by its exact account name.
    /// </summary>
    public Account? FindByName(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        return accountsByName.TryGetValue(name, out Account? account)
            ? account
            : null;
    }
}