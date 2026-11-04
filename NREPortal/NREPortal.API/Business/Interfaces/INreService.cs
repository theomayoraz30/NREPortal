using NREPortal.API.Models.DTOs;

namespace NREPortal.API.Business.Interfaces;

// Contract for reading NRE sources and their production figures.
public interface INreService
{
    Task<IReadOnlyList<NreSourceDTO>> GetSourcesAsync();
    Task<IReadOnlyList<NreSourceProductionDTO>> GetProductionComparisonAsync();

    // Monthly production history of a source, or null when no source has this slug.
    Task<NreSourceHistoryDTO?> GetSourceHistoryAsync(string slug);

    Task<IReadOnlyList<NreInstallationDTO>> GetInstallationsAsync();
    Task<IReadOnlyList<NreMonthlyTrendDTO>> GetMonthlyTrendAsync();
    Task<IReadOnlyList<ProductionShareDTO>> GetProductionBreakdownAsync();
}
