using NREPortal.Web.Models;

namespace NREPortal.Web.Services;

// Web contract for reading NRE data from NREPortal.API.
// Methods return null when the API cannot be reached or answers with an error.
public interface INreService
{
    Task<IReadOnlyList<NreSourceViewModel>?> GetSourcesAsync();
    Task<IReadOnlyList<NreSourceProductionViewModel>?> GetProductionComparisonAsync();
    Task<IReadOnlyList<NreInstallationViewModel>?> GetInstallationsAsync();
}
