using Microsoft.EntityFrameworkCore;
using NREPortal.DAL.Entities;

namespace NREPortal.DAL;

// EF Core database context for NRE sources and their production history.
public class NREPortalContext : DbContext
{
    public NREPortalContext(DbContextOptions<NREPortalContext> options) : base(options) { }

    public DbSet<NreSource> NreSources => Set<NreSource>();
    public DbSet<NreProduction> NreProductions => Set<NreProduction>();
    public DbSet<NreInstallation> NreInstallations => Set<NreInstallation>();
    public DbSet<EnergyCategory> EnergyCategories => Set<EnergyCategory>();
    public DbSet<PrivateInstallation> PrivateInstallations => Set<PrivateInstallation>();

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

        // Each installation on the map has one energy type.
        modelBuilder.Entity<NreSource>()
            .HasMany(s => s.Installations)
            .WithOne(i => i.NreSource)
            .HasForeignKey(i => i.NreSourceId);

        // The registration number identifies a single declaration, so it must be unique.
        modelBuilder.Entity<PrivateInstallation>()
            .HasIndex(i => i.RegistrationNumber)
            .IsUnique();

        modelBuilder.Entity<PrivateInstallation>()
            .Property(i => i.RegistrationNumber)
            .HasMaxLength(7);

        modelBuilder.Entity<NreSource>().HasData(NreSeedData.Sources);
        modelBuilder.Entity<NreProduction>().HasData(NreSeedData.Productions);
        modelBuilder.Entity<NreInstallation>().HasData(NreSeedData.Installations);
        modelBuilder.Entity<EnergyCategory>().HasData(NreSeedData.EnergyCategories);
    }
}
