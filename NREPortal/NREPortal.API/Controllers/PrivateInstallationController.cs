using Microsoft.AspNetCore.Mvc;
using NREPortal.API.Business.Interfaces;
using NREPortal.API.Models.DTOs;

namespace NREPortal.API.Controllers;

// Endpoint used by the registration wizard to save the declaration of a private installation.
[ApiController]
[Route("api/installations")]
public class PrivateInstallationController : ControllerBase
{
    private readonly IPrivateInstallationService _privateInstallationService;

    public PrivateInstallationController(IPrivateInstallationService privateInstallationService)
    {
        _privateInstallationService = privateInstallationService;
    }

    // Saves the declaration and returns the calculated surface and production.
    // An invalid declaration is answered with 400 by [ApiController].
    [HttpPost]
    public async Task<IActionResult> Create(CreatePrivateInstallationDTO declaration)
    {
        var installation = await _privateInstallationService.CreateAsync(declaration);
        return StatusCode(StatusCodes.Status201Created, installation);
    }
}
