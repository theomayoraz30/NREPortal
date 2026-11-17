using NREPortal.API.Business.Services;

namespace NREPortal.API.Tests;

// Surface, power and PV production calculations used when a private installation is saved (US-39).
public class PvProductionServiceTests
{
    private readonly PvProductionService _service = new();

    [Theory]
    [InlineData(5, 4, 20)]
    [InlineData(2.5, 4, 10)]
    [InlineData(8, 5, 40)]
    public void CalculateSurface_MultipliesLengthByWidth(double length, double width, double expectedSurface)
    {
        var surface = _service.CalculateSurface(length, width);

        Assert.Equal(expectedSurface, surface);
    }

    [Fact]
    public void CalculateSurface_IsRoundedToTwoDecimals()
    {
        var surface = _service.CalculateSurface(1.111, 3);

        Assert.Equal(3.33, surface);
    }

    [Theory]
    [InlineData(40, 8.8)]
    [InlineData(10, 2.2)]
    public void CalculatePower_Uses220WattsPerM2(double surface, double expectedKw)
    {
        var power = _service.CalculatePowerKw(surface);

        Assert.Equal(expectedKw, power);
    }

    [Fact]
    public void CalculateYearlyProduction_MonocrystallineSouth_40m2Produce10000Kwh()
    {
        var production = _service.CalculateYearlyProductionKwh(40, "Monocrystalline", 0);

        Assert.Equal(10000, production);
    }

    [Fact]
    public void CalculateYearlyProduction_PolycrystallineSouth_40m2Produce7000Kwh()
    {
        var production = _service.CalculateYearlyProductionKwh(40, "Polycrystalline", 0);

        Assert.Equal(7000, production);
    }

    [Theory]
    [InlineData(-90)]
    [InlineData(90)]
    public void CalculateYearlyProduction_EastOrWest_Gives80Percent(double azimuth)
    {
        var production = _service.CalculateYearlyProductionKwh(40, "Monocrystalline", azimuth);

        Assert.Equal(8000, production);
    }

    [Fact]
    public void CalculateYearlyProduction_PolycrystallineEast_Gives80PercentOf7000()
    {
        var production = _service.CalculateYearlyProductionKwh(40, "Polycrystalline", -90);

        Assert.Equal(5600, production);
    }

    [Fact]
    public void CalculateYearlyProduction_UnknownCellType_UsesPolycrystalline()
    {
        var production = _service.CalculateYearlyProductionKwh(40, null, 0);

        Assert.Equal(7000, production);
    }

    [Theory]
    [InlineData(0, 1.0)]
    [InlineData(45, 0.9)]
    [InlineData(-45, 0.9)]
    [InlineData(90, 0.8)]
    [InlineData(-90, 0.8)]
    [InlineData(180, 0.8)]
    [InlineData(-135, 0.8)]
    public void GetOrientationFactor_Is100PercentSouthAnd80PercentEastWest(double azimuth, double expectedFactor)
    {
        var factor = PvProductionService.GetOrientationFactor(azimuth);

        Assert.Equal(expectedFactor, factor, 3);
    }
}
