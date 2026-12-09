using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using NREPortal.DAL.Entities;

namespace NREPortal.DAL.Tests;

// Constraints that protect the data even if the business code is wrong.
public class NREPortalContextTests : IDisposable
{
    private readonly SqliteConnection _connection = new("DataSource=:memory:");
    private readonly NREPortalContext _context;

    public NREPortalContextTests()
    {
        _connection.Open();
        _context = new NREPortalContext(new DbContextOptionsBuilder<NREPortalContext>().UseSqlite(_connection).Options);
        _context.Database.EnsureCreated();
    }

    public void Dispose()
    {
        _context.Dispose();
        _connection.Dispose();
    }

    [Fact]
    public void RegistrationNumber_MustBeUnique()
    {
        _context.PrivateInstallations.Add(new PrivateInstallation { RegistrationNumber = "1234567" });
        _context.SaveChanges();
        _context.PrivateInstallations.Add(new PrivateInstallation { RegistrationNumber = "1234567" });

        Assert.Throws<DbUpdateException>(() => _context.SaveChanges());
    }

    [Fact]
    public void SourceSlug_MustBeUnique()
    {
        _context.NreSources.Add(new NreSource { Slug = "pv", Name = "Doublon", Label = "PV" });

        Assert.Throws<DbUpdateException>(() => _context.SaveChanges());
    }
}
