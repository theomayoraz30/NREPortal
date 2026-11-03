using NREPortal.API.Models.DTOs;

namespace NREPortal.API.Business.Interfaces;

// Contract for reading NRE sources and their production figures.
public interface INreService
{
    Task<IReadOnlyList<NreSourceDTO>> GetSourcesAsync();
    Task<IReadOnlyList<NreSourceProductionDTO>> GetProductionComparisonAsync();
    Task<IReadOnlyList<NreInstallationDTO>> GetInstallationsAsync();
}
