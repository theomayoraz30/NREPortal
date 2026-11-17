using System.Text.Json;
using Microsoft.AspNetCore.Mvc.RazorPages;
using NREPortal.Web.Models;
using NREPortal.Web.Services;

namespace NREPortal.Web.Pages
{
    // Homepage: production [kWh] and power [kW] trend charts of the canton,
    // and pie chart of the production breakdown by category.
    public class IndexModel : PageModel
    {
        private readonly INreService _nreService;

        public IndexModel(INreService nreService)
        {
            _nreService = nreService;
        }

        public IReadOnlyList<NreMonthlyTrendViewModel> Trend { get; private set; } = Array.Empty<NreMonthlyTrendViewModel>();

        // Trend data in camelCase JSON, read by the line charts script.
        public string TrendJson => JsonSerializer.Serialize(Trend, new JsonSerializerOptions(JsonSerializerDefaults.Web));

        public IReadOnlyList<ProductionShareViewModel> Breakdown { get; private set; } = Array.Empty<ProductionShareViewModel>();

        // Breakdown data in camelCase JSON, read by the pie chart script.
        public string BreakdownJson => JsonSerializer.Serialize(Breakdown, new JsonSerializerOptions(JsonSerializerDefaults.Web));

        // True when the API could not be reached, so the page shows a message instead of failing.
        public bool ApiUnavailable { get; private set; }

        public async Task OnGetAsync()
        {
            var trend = await _nreService.GetMonthlyTrendAsync();
            var breakdown = await _nreService.GetProductionBreakdownAsync();
            if (trend is null || breakdown is null)
            {
                ApiUnavailable = true;
                return;
            }

            Trend = trend;
            Breakdown = breakdown;
        }
    }
}
