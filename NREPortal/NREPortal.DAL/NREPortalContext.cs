using Microsoft.EntityFrameworkCore;
using NREPortal.DAL.Entities;

namespace NREPortal.DAL;

// EF Core database context for NRE sources and their production history.
public class NREPortalContext : DbContext
{
    public NREPortalContext(DbContextOptions<NREPortalContext> options) : base(options) { }

    public DbSet<NreSource> NreSources => Set<NreSource>();
    public DbSet<NreProduction> NreProductions => Set<NreProduction>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // The slug is used in URLs, so it must identify a single source.
        modelBuilder.Entity<NreSource>()
            .HasIndex(s => s.Slug)
            .IsUnique();

        // A source accumulates one production record per month.
        modelBuilder.Entity<NreSource>()
            .HasMany(s => s.Productions)
            .WithOne(p => p.NreSource)
            .HasForeignKey(p => p.NreSourceId);

        modelBuilder.Entity<NreSource>().HasData(NreSeedData.Sources);
        modelBuilder.Entity<NreProduction>().HasData(NreSeedData.Productions);
    }
}
