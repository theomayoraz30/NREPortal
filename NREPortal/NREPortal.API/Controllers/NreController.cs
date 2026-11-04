using Microsoft.AspNetCore.Mvc;
using NREPortal.API.Business.Interfaces;

namespace NREPortal.API.Controllers;

// Read-only endpoints for the New Renewable Energies (NER) pages.
[ApiController]
[Route("api/ner")]
public class NreController : ControllerBase
{
    private readonly INreService _nreService;

    public NreController(INreService nreService)
    {
        _nreService = nreService;
    }

    // The 4 NRE sources, used by the icons panel.
    [HttpGet("sources")]
    public async Task<IActionResult> GetSources()
        => Ok(await _nreService.GetSourcesAsync());

    // Production of each source in kWh, used by the comparison bar chart.
    [HttpGet("comparison")]
    public async Task<IActionResult> GetComparison()
        => Ok(await _nreService.GetProductionComparisonAsync());

    // Monthly production of one source, used by the source pages (line chart).
    [HttpGet("sources/{slug}/production")]
    public async Task<IActionResult> GetSourceProduction(string slug)
    {
        var history = await _nreService.GetSourceHistoryAsync(slug);
        if (history is null)
            return NotFound(new { error = "NRE_SOURCE_NOT_FOUND", message = "NRE source not found." });
        return Ok(history);
    }

    // Installations with their location, type, last update and description, used by the map.
    [HttpGet("installations")]
    public async Task<IActionResult> GetInstallations()
        => Ok(await _nreService.GetInstallationsAsync());

    // Monthly production [kWh] and power [kW] of the canton, used by the homepage trend charts.
    [HttpGet("trend")]
    public async Task<IActionResult> GetMonthlyTrend()
        => Ok(await _nreService.GetMonthlyTrendAsync());

    // Share of the NRE total and of each large hydro category in the canton's production,
    // used by the homepage pie chart.
    [HttpGet("breakdown")]
    public async Task<IActionResult> GetProductionBreakdown()
        => Ok(await _nreService.GetProductionBreakdownAsync());
}
