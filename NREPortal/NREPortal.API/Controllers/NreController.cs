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

    // Installations with their location, type, last update and description, used by the map.
    [HttpGet("installations")]
    public async Task<IActionResult> GetInstallations()
        => Ok(await _nreService.GetInstallationsAsync());
}
