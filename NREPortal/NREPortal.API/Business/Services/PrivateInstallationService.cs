using NREPortal.API.Business.Interfaces;
using NREPortal.API.Extensions;
using NREPortal.API.Models.DTOs;
using NREPortal.DAL;

namespace NREPortal.API.Business.Services;

// Saves a declared private installation with its surface and, for a solar one, its power and estimated production.
public class PrivateInstallationService : IPrivateInstallationService
{
    private readonly NREPortalContext _context;
    private readonly IPvProductionService _pvProductionService;

    public PrivateInstallationService(NREPortalContext context, IPvProductionService pvProductionService)
    {
        _context = context;
        _pvProductionService = pvProductionService;
    }

    public async Task<PrivateInstallationDTO> CreateAsync(CreatePrivateInstallationDTO declaration)
    {
        // The surface is calculated again here: the value shown by the browser is only a preview.
        var surfaceM2 = _pvProductionService.CalculateSurface(declaration.LengthM, declaration.WidthM);

        // Power and production are only calculated for a PV installation.
        double? powerKw = null;
        double? productionKwh = null;
        if (declaration.EnergyType == "Solar")
        {
            powerKw = _pvProductionService.CalculatePowerKw(surfaceM2);
            productionKwh = _pvProductionService.CalculateYearlyProductionKwh(surfaceM2, declaration.PvCellType, declaration.AzimuthDeg);
        }

        var installation = declaration.ToPrivateInstallation(surfaceM2, powerKw, productionKwh);
        _context.PrivateInstallations.Add(installation);
        await _context.SaveChangesAsync();

        return installation.ToPrivateInstallationDTO();
    }
}
