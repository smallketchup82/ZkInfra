using Zk.Core.Domain.Common;

namespace Zk.Core.Domain.Identity.ValueObjects;

public sealed class AccountActivity : ValueObject
{
    public DateTime FirstLogin { get; private set; }
    public DateTime LastLogin { get; private set; }
    public DateTime LastLogout { get; private set; }
    public DateTime LastChatRead { get; private set; }

    public AccountActivity(DateTime firstLogin, DateTime lastLogin, DateTime lastLogout, DateTime lastChatRead)
    {
        FirstLogin = firstLogin.ToUniversalTime();
        LastLogin = lastLogin.ToUniversalTime();
        LastLogout = lastLogout.ToUniversalTime();
        LastChatRead = lastChatRead.ToUniversalTime();
    }

    public static AccountActivity CreateNew()
    {
        var now = DateTime.UtcNow;
        return new AccountActivity(now, now, now, now);
    }

    public AccountActivity RecordLogin()
    {
        return new AccountActivity(FirstLogin, DateTime.UtcNow, LastLogout, LastChatRead);
    }

    public AccountActivity RecordLogout()
    {
        return new AccountActivity(FirstLogin, LastLogin, DateTime.UtcNow, LastChatRead);
    }

    public AccountActivity RecordChatRead()
    {
        return new AccountActivity(FirstLogin, LastLogin, LastLogout, DateTime.UtcNow);
    }

    private AccountActivity() {}

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return FirstLogin;
        yield return LastLogin;
        yield return LastLogout;
        yield return LastChatRead;
    }
}
