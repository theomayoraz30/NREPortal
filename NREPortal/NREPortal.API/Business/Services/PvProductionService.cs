using NREPortal.API.Business.Interfaces;

namespace NREPortal.API.Business.Services;

// Photovoltaic production calculation (task 108):
// - Power [W] = m² × 220 W, 1 kW = 1000 W
// - Monocrystalline: 40 m² produce 10'000 kWh per year, polycrystalline: 40 m² produce 7'000 kWh per year
// - South (0°) gives 100% of the production, East or West (-90° / +90°) gives 80%
public class PvProductionService : IPvProductionService
{
    public const double WattsPerM2 = 220;

    // Yearly production of 1 m² facing south.
    public const double MonocrystallineKwhPerM2 = 10000.0 / 40;
    public const double PolycrystallineKwhPerM2 = 7000.0 / 40;

    public const double SouthFactor = 1.0;
    public const double EastWestFactor = 0.8;

    public double CalculateSurface(double lengthM, double widthM)
        => Math.Round(lengthM * widthM, 2);

    public double CalculatePowerKw(double surfaceM2)
        => Math.Round(surfaceM2 * WattsPerM2 / 1000, 2);

    public double CalculateYearlyProductionKwh(double surfaceM2, string? pvCellType, double azimuthDeg)
    {
        // Polycrystalline is used when the cell type is unknown, so the estimate stays on the low side.
        var kwhPerM2 = pvCellType == "Monocrystalline" ? MonocrystallineKwhPerM2 : PolycrystallineKwhPerM2;

        return Math.Round(surfaceM2 * kwhPerM2 * GetOrientationFactor(azimuthDeg), 0);
    }

    // 100% at South, 80% at East or West, in a straight line in between (e.g. 90% at ±45°).
    // Beyond East or West (towards North) the factor stays at 80%, as the calculation gives no value for it.
    public static double GetOrientationFactor(double azimuthDeg)
    {
        var angleFromSouth = Math.Min(Math.Abs(azimuthDeg), 90);
        return SouthFactor - (SouthFactor - EastWestFactor) * angleFromSouth / 90;
    }
}
