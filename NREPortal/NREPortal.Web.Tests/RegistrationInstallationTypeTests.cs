using System.ComponentModel.DataAnnotations;
using NREPortal.Web.Models;

namespace NREPortal.Web.Tests;

// Validation rules of the "Type d'installation" step of the registration wizard (US-37).
public class RegistrationInstallationTypeTests
{
    // Runs the same checks as the page does when "Next" is clicked, including IValidatableObject.
    private static List<ValidationResult> Validate(RegistrationInstallationType installationType)
    {
        var results = new List<ValidationResult>();
        Validator.TryValidateObject(installationType, new ValidationContext(installationType), results, validateAllProperties: true);
        return results;
    }

    [Fact]
    public void NoEnergyType_IsRejectedWithMessage()
    {
        var results = Validate(new RegistrationInstallationType());

        var error = Assert.Single(results);
        Assert.Equal("Veuillez choisir un type d'énergie renouvelable.", error.ErrorMessage);
        Assert.Contains(nameof(RegistrationInstallationType.EnergyType), error.MemberNames);
    }

    [Theory]
    [InlineData(EnergyType.Wind)]
    [InlineData(EnergyType.Biogas)]
    [InlineData(EnergyType.MiniHydro)]
    public void NonSolarEnergy_DoesNotNeedPvFields(EnergyType energyType)
    {
        var results = Validate(new RegistrationInstallationType { EnergyType = energyType });

        Assert.Empty(results);
    }

    [Fact]
    public void Solar_WithIntegrationAndCellType_IsValid()
    {
        var results = Validate(new RegistrationInstallationType
        {
            EnergyType = EnergyType.Solar,
            IntegrationType = IntegrationType.Integrated,
            PvCellType = PvCellType.Monocrystalline
        });

        Assert.Empty(results);
    }

    [Fact]
    public void Solar_WithoutIntegrationType_IsRejected()
    {
        var results = Validate(new RegistrationInstallationType
        {
            EnergyType = EnergyType.Solar,
            PvCellType = PvCellType.Polycrystalline
        });

        var error = Assert.Single(results);
        Assert.Equal("Veuillez choisir le type d'intégration.", error.ErrorMessage);
        Assert.Contains(nameof(RegistrationInstallationType.IntegrationType), error.MemberNames);
    }

    [Fact]
    public void Solar_WithoutPvCellType_IsRejected()
    {
        var results = Validate(new RegistrationInstallationType
        {
            EnergyType = EnergyType.Solar,
            IntegrationType = IntegrationType.Added
        });

        var error = Assert.Single(results);
        Assert.Equal("Veuillez choisir le type de cellules PV.", error.ErrorMessage);
        Assert.Contains(nameof(RegistrationInstallationType.PvCellType), error.MemberNames);
    }

    [Fact]
    public void Solar_WithoutAnyPvField_ReturnsBothMessages()
    {
        var results = Validate(new RegistrationInstallationType { EnergyType = EnergyType.Solar });

        Assert.Equal(2, results.Count);
    }
}
