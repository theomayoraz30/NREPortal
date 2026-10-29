using System.Text.Json;
using Microsoft.AspNetCore.Mvc.RazorPages;
using NREPortal.Web.Models;
using NREPortal.Web.Services;

namespace NREPortal.Web.Pages.Ner
{
    // "Nouvelles énergies renouvelables" page: categories panel and comparison chart (US-04),
    // map (US-05) and "Ajouter mon installation" button (US-07).
    public class IndexModel : PageModel
    {
        private readonly INreService _nreService;

        public IndexModel(INreService nreService)
        {
            _nreService = nreService;
        }

        public IReadOnlyList<NreSourceViewModel> Sources { get; private set; } = Array.Empty<NreSourceViewModel>();

        public IReadOnlyList<NreSourceProductionViewModel> Comparison { get; private set; } = Array.Empty<NreSourceProductionViewModel>();

        // Comparison data in camelCase JSON, read by the bar chart script.
        public string ComparisonJson => JsonSerializer.Serialize(Comparison, new JsonSerializerOptions(JsonSerializerDefaults.Web));

        // True when the API could not be reached, so the page shows a message instead of failing.
        public bool ApiUnavailable { get; private set; }

        public async Task OnGetAsync()
        {
            var sources = await _nreService.GetSourcesAsync();
            var comparison = await _nreService.GetProductionComparisonAsync();
            if (sources is null || comparison is null)
            {
                ApiUnavailable = true;
                return;
            }

            Sources = sources;
            Comparison = comparison;
        }
    }
}
