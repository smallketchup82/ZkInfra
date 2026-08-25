namespace Zk.Core.Accounts.Domain;

public enum AccountState
{
    /// <summary>
    /// The account is active and in good standing.
    /// </summary>
    Active,

    /// <summary>
    /// The account has not been used for a long time and is considered inactive.
    /// </summary>
    Inactive,

    /// <summary>
    /// The account has been temporarily suspended due to violations of terms of service or other issues.
    /// </summary>
    Suspended,

    /// <summary>
    /// The account has been closed due to user request or moderation actions. It is no longer accessible or usable.
    /// </summary>
    Closed
}