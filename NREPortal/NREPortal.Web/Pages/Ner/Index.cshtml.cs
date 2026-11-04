using System.Text.Json;
using Microsoft.AspNetCore.Mvc.RazorPages;
using NREPortal.Web.Models;
using NREPortal.Web.Services;

namespace NREPortal.Web.Pages.Ner
{
    // "Nouvelles énergies renouvelables" page: categories panel and comparison chart (US-04),
    // installations map with info window (US-05, US-06) and "Ajouter mon installation" button (US-07).
    public class IndexModel : PageModel
    {
        private readonly INreService _nreService;

        public IndexModel(INreService nreService)
        {
            _nreService = nreService;
        }

        public IReadOnlyList<NreSourceViewModel> Sources { get; private set; } = Array.Empty<NreSourceViewModel>();

        public IReadOnlyList<NreSourceProductionViewModel> Comparison { get; private set; } = Array.Empty<NreSourceProductionViewModel>();

        public IReadOnlyList<NreInstallationViewModel> Installations { get; private set; } = Array.Empty<NreInstallationViewModel>();

        // Comparison data in camelCase JSON, read by the bar chart script.
        public string ComparisonJson => JsonSerializer.Serialize(Comparison, new JsonSerializerOptions(JsonSerializerDefaults.Web));

        // Installations in camelCase JSON, read by the map script.
        public string InstallationsJson => JsonSerializer.Serialize(Installations, new JsonSerializerOptions(JsonSerializerDefaults.Web));

        // True when the API could not be reached, so the page shows a message instead of failing.
        public bool ApiUnavailable { get; private set; }

        public async Task OnGetAsync()
        {
            var sources = await _nreService.GetSourcesAsync();
            var comparison = await _nreService.GetProductionComparisonAsync();
            var installations = await _nreService.GetInstallationsAsync();
            if (sources is null || comparison is null || installations is null)
            {
                ApiUnavailable = true;
                return;
            }

            Sources = sources;
            Comparison = comparison;
            Installations = installations;
        }
    }
}
