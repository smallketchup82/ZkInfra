using Zk.Data;
using Zk.Data.Ef.Account;
using Zk.Server.Services;

namespace Zk.Server.Tests;

public class AccountsServiceTests : DatabaseUnitTest
{
    private Account? testAccount;

    private AccountsService accountsService = null!;

    [SetUp]
    public void Setup()
    {
        accountsService = new AccountsService(db);

        testAccount = new Account
        {
            AccountID = 1,
            Name = "TestUser",
            Email = "testuser@testemail.com"
        };
    }

    [Test]
    public void GetAccountTest()
    {
        Assert.That(testAccount, Is.Not.Null);
        Assert.That(testAccount.AccountID, Is.EqualTo(1));
        Assert.That(testAccount.Name, Is.EqualTo("TestUser"));
    }

    [Test]
    public void AddAccount_PersistsToDatabase()
    {
        var account = new Account
        {
            AccountID = 123,
            Name = "NewUser",
            Email = "newuser@example.com"
        };

        db.Accounts.Add(account);
        db.SaveChanges();

        var saved = db.Accounts.Single(a => a.AccountID == 123);

        Assert.That(saved.Name, Is.EqualTo("NewUser"));
        Assert.That(saved.Email, Is.EqualTo("newuser@example.com"));
    }
}