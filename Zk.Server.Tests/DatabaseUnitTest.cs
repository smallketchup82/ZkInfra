using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Zk.Data;

public abstract class DatabaseUnitTest
{
    private SqliteConnection _connection = null!;
    private DbContextOptions<ZkDataContext> _options = null!;

    protected ZkDataContext db = null!;

    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        _options = new DbContextOptionsBuilder<ZkDataContext>()
            .UseSqlite(_connection)
            .Options;

        using var setup = new ZkDataContext(_options);
        setup.Database.EnsureCreated();
    }

    [SetUp]
    public void SetUp()
    {
        db = new ZkDataContext(_options);
        // Optional: clear/seed data per test here
    }

    [TearDown]
    public void TearDown()
    {
        db.Dispose();
    }

    [OneTimeTearDown]
    public void OneTimeTearDown()
    {
        _connection.Dispose();
    }
}