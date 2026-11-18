namespace NREPortal.API.Business.Interfaces;

// Calculations of the surface, power and estimated production of a PV installation.
public interface IPvProductionService
{
    // Surface in m² of a rectangular installation, from its length and width in meters.
    double CalculateSurface(double lengthM, double widthM);

    // Power in kW of a PV installation, from its surface in m².
    double CalculatePowerKw(double surfaceM2);

    // Estimated yearly production in kWh of a PV installation, from its surface, cell type and azimuth (South = 0°).
    double CalculateYearlyProductionKwh(double surfaceM2, string? pvCellType, double azimuthDeg);
}
