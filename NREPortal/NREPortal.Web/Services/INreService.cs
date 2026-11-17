using NREPortal.Web.Models;

namespace NREPortal.Web.Services;

// Web contract for reading NRE data from NREPortal.API.
// Methods return null when the API cannot be reached or answers with an error.
public interface INreService
{
    Task<IReadOnlyList<NreSourceViewModel>?> GetSourcesAsync();
    Task<IReadOnlyList<NreSourceProductionViewModel>?> GetProductionComparisonAsync();
    Task<NreSourceHistoryViewModel?> GetSourceHistoryAsync(string slug);
    Task<IReadOnlyList<NreInstallationViewModel>?> GetInstallationsAsync();
    Task<IReadOnlyList<NreMonthlyTrendViewModel>?> GetMonthlyTrendAsync();
    Task<IReadOnlyList<ProductionShareViewModel>?> GetProductionBreakdownAsync();
}
