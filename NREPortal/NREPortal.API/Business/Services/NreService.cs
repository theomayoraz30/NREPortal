using Microsoft.EntityFrameworkCore;
using NREPortal.API.Business.Interfaces;
using NREPortal.API.Extensions;
using NREPortal.API.Models.DTOs;
using NREPortal.DAL;

namespace NREPortal.API.Business.Services;

// Reads NRE sources and the production comparison between them from the database.
public class NreService : INreService
{
    private readonly NREPortalContext _context;

    public NreService(NREPortalContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<NreSourceDTO>> GetSourcesAsync()
    {
        var sources = await _context.NreSources
            .AsNoTracking()
            .OrderBy(s => s.NreSourceId)
            .ToListAsync();

        return sources.Select(s => s.ToNreSourceDTO()).ToList();
    }

    public async Task<IReadOnlyList<NreSourceProductionDTO>> GetProductionComparisonAsync()
    {
        // The total is computed by SQL Server so only one row per source is loaded.
        var totals = await _context.NreSources
            .AsNoTracking()
            .OrderBy(s => s.NreSourceId)
            .Select(s => new { Source = s, TotalKwh = s.Productions.Sum(p => p.ProductionKwh) })
            .ToListAsync();

        return totals.Select(t => t.Source.ToNreSourceProductionDTO(t.TotalKwh)).ToList();
    }

    public async Task<NreSourceHistoryDTO?> GetSourceHistoryAsync(string slug)
    {
        var source = await _context.NreSources
            .AsNoTracking()
            .Include(s => s.Productions)
            .SingleOrDefaultAsync(s => s.Slug == slug);

        return source?.ToNreSourceHistoryDTO();
    }

    public async Task<IReadOnlyList<NreInstallationDTO>> GetInstallationsAsync()
    {
        var installations = await _context.NreInstallations
            .AsNoTracking()
            .Include(i => i.NreSource)
            .OrderBy(i => i.NreInstallationId)
            .ToListAsync();

        return installations.Select(i => i.ToNreInstallationDTO()).ToList();
    }

    public async Task<IReadOnlyList<NreMonthlyTrendDTO>> GetMonthlyTrendAsync()
    {
        // The canton total of each month is computed by SQL Server, all sources together.
        var totals = await _context.NreProductions
            .AsNoTracking()
            .GroupBy(p => p.Month)
            .OrderBy(g => g.Key)
            .Select(g => new { Month = g.Key, TotalKwh = g.Sum(p => p.ProductionKwh) })
            .ToListAsync();

        return totals.Select(t => t.Month.ToNreMonthlyTrendDTO(t.TotalKwh)).ToList();
    }

    public async Task<IReadOnlyList<ProductionShareDTO>> GetProductionBreakdownAsync()
    {
        // All NRE sources together form one slice, next to each large hydro category.
        var nreKwh = await _context.NreProductions.SumAsync(p => p.ProductionKwh);
        var categories = await _context.EnergyCategories
            .AsNoTracking()
            .OrderBy(c => c.EnergyCategoryId)
            .ToListAsync();

        var slices = new List<(string Name, double Kwh)> { ("Nouvelles énergies renouvelables", nreKwh) };
        slices.AddRange(categories.Select(c => (c.Name, c.YearlyProductionKwh)));

        // No production at all means there is nothing to share out, so the page shows a message.
        var totalKwh = slices.Sum(s => s.Kwh);
        if (totalKwh == 0)
            return Array.Empty<ProductionShareDTO>();

        return slices.Select(s => NreConverterExtensions.ToProductionShareDTO(s.Name, s.Kwh, totalKwh)).ToList();
    }
}
