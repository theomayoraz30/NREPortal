using Moq;
using NREPortal.API.Business.Interfaces;
using NREPortal.API.Business.Services;
using NREPortal.API.Models.DTOs;

namespace NREPortal.API.Tests;

// Saving a declaration: the calculation and numbering services are mocked, so only the orchestration is tested.
public class PrivateInstallationServiceTests : IDisposable
{
    private readonly TestDatabase _database = new();
    private readonly Mock<IPvProductionService> _pv = new();
    private readonly Mock<IRegistrationNumberService> _numbers = new();
    private readonly PrivateInstallationService _service;

    public PrivateInstallationServiceTests()
    {
        _pv.Setup(p => p.CalculateSurface(8, 5)).Returns(40);
        _numbers.Setup(n => n.GenerateUniqueAsync()).ReturnsAsync("1234567");
        _service = new PrivateInstallationService(_database.Context, _pv.Object, _numbers.Object);
    }

    public void Dispose() => _database.Dispose();

    private static CreatePrivateInstallationDTO Declaration(string energyType) => new()
    {
        Street = "Rue de l'Industrie", Number = "23", PostalCode = "1950", City = "Sion",
        EnergyType = energyType, PvCellType = "Monocrystalline", AzimuthDeg = 45, LengthM = 8, WidthM = 5
    };

    [Fact]
    public async Task CreateAsync_Solar_SavesCalculatedPowerAndProduction()
    {
        _pv.Setup(p => p.CalculatePowerKw(40)).Returns(8.8);
        _pv.Setup(p => p.CalculateYearlyProductionKwh(40, "Monocrystalline", 45)).Returns(9000);

        var result = await _service.CreateAsync(Declaration("Solar"));

        var saved = Assert.Single(_database.Context.PrivateInstallations);
        Assert.Equal((40d, 8.8, 9000d), (saved.SurfaceM2, saved.PowerKw, saved.YearlyProductionKwh));
        Assert.Equal("1234567", saved.RegistrationNumber);
        Assert.Equal(saved.PrivateInstallationId, result.Id);
        Assert.Equal("1234567", result.RegistrationNumber);
    }

    [Theory]
    [InlineData("Wind")]
    [InlineData("Biogas")]
    [InlineData("MiniHydro")]
    public async Task CreateAsync_NotSolar_NeverRunsThePvCalculation(string energyType)
    {
        var result = await _service.CreateAsync(Declaration(energyType));

        Assert.Null(result.PowerKw);
        Assert.Null(result.YearlyProductionKwh);
        _pv.Verify(p => p.CalculatePowerKw(It.IsAny<double>()), Times.Never);
        _pv.Verify(p => p.CalculateYearlyProductionKwh(It.IsAny<double>(), It.IsAny<string?>(), It.IsAny<double>()), Times.Never);
    }
}
