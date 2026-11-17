using System.ComponentModel.DataAnnotations;
using NREPortal.Web.Models;

namespace NREPortal.Web.Tests;

// Validation rules of the "Orientation" step of the registration wizard (US-38).
public class RegistrationOrientationTests
{
    // Runs the same data annotation checks as the page does when "Next" is clicked.
    private static List<ValidationResult> Validate(RegistrationOrientation orientation)
    {
        var results = new List<ValidationResult>();
        Validator.TryValidateObject(orientation, new ValidationContext(orientation), results, validateAllProperties: true);
        return results;
    }

    [Theory]
    [InlineData(0, 30)]
    [InlineData(-180, 0)]
    [InlineData(180, 90)]
    [InlineData(-22.5, 22.5)]
    public void RealisticValues_AreValid(double azimuth, double tilt)
    {
        var results = Validate(new RegistrationOrientation { Azimuth = azimuth, Tilt = tilt });

        Assert.Empty(results);
    }

    [Fact]
    public void MissingAzimuth_IsRejectedWithMessage()
    {
        var results = Validate(new RegistrationOrientation { Tilt = 30 });

        var error = Assert.Single(results);
        Assert.Equal("Le champ « Orientation » est obligatoire.", error.ErrorMessage);
        Assert.Contains(nameof(RegistrationOrientation.Azimuth), error.MemberNames);
    }

    [Fact]
    public void MissingTilt_IsRejectedWithMessage()
    {
        var results = Validate(new RegistrationOrientation { Azimuth = 0 });

        var error = Assert.Single(results);
        Assert.Equal("Le champ « Inclinaison » est obligatoire.", error.ErrorMessage);
        Assert.Contains(nameof(RegistrationOrientation.Tilt), error.MemberNames);
    }

    [Fact]
    public void EmptyOrientation_ReturnsOneMessagePerField()
    {
        var results = Validate(new RegistrationOrientation());

        Assert.Equal(2, results.Count);
    }

    [Theory]
    [InlineData(-181)]
    [InlineData(181)]
    [InlineData(270)]
    public void AzimuthOutOfRange_IsRejected(double azimuth)
    {
        var results = Validate(new RegistrationOrientation { Azimuth = azimuth, Tilt = 30 });

        var error = Assert.Single(results);
        Assert.Equal("L'orientation doit être comprise entre -180° et +180° (Sud = 0°).", error.ErrorMessage);
    }

    [Theory]
    [InlineData(-5)]
    [InlineData(91)]
    public void TiltOutOfRange_IsRejected(double tilt)
    {
        var results = Validate(new RegistrationOrientation { Azimuth = 0, Tilt = tilt });

        var error = Assert.Single(results);
        Assert.Equal("L'inclinaison doit être comprise entre 0° et 90°.", error.ErrorMessage);
    }
}
