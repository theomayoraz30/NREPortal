using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using NREPortal.DAL;

namespace NREPortal.API.Tests;

// SQLite database kept in memory: the real schema and queries, no file and no shared state between tests.
public sealed class TestDatabase : IDisposable
{
    private readonly SqliteConnection _connection = new("DataSource=:memory:");

    public NREPortalContext Context { get; }

    public TestDatabase()
    {
        _connection.Open();
        var options = new DbContextOptionsBuilder<NREPortalContext>().UseSqlite(_connection).Options;
        Context = new NREPortalContext(options);
        Context.Database.EnsureCreated();
    }

    public void Dispose()
    {
        Context.Dispose();
        _connection.Dispose();
    }
}
