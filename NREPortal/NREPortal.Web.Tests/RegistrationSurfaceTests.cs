using System.ComponentModel.DataAnnotations;
using NREPortal.Web.Models;

namespace NREPortal.Web.Tests;

// Validation rules and surface calculation of the "Surface" step of the registration wizard (US-39).
public class RegistrationSurfaceTests
{
    // Runs the same data annotation checks as the page does when "Save" is clicked.
    private static List<ValidationResult> Validate(RegistrationSurface surface)
    {
        var results = new List<ValidationResult>();
        Validator.TryValidateObject(surface, new ValidationContext(surface), results, validateAllProperties: true);
        return results;
    }

    [Fact]
    public void LengthAndWidth_AreValid()
    {
        var results = Validate(new RegistrationSurface { Length = 5, Width = 4 });

        Assert.Empty(results);
    }

    [Fact]
    public void MissingLength_IsRejectedWithMessage()
    {
        var results = Validate(new RegistrationSurface { Width = 4 });

        var error = Assert.Single(results);
        Assert.Equal("Le champ « Longueur » est obligatoire.", error.ErrorMessage);
        Assert.Contains(nameof(RegistrationSurface.Length), error.MemberNames);
    }

    [Fact]
    public void MissingWidth_IsRejectedWithMessage()
    {
        var results = Validate(new RegistrationSurface { Length = 5 });

        var error = Assert.Single(results);
        Assert.Equal("Le champ « Largeur » est obligatoire.", error.ErrorMessage);
        Assert.Contains(nameof(RegistrationSurface.Width), error.MemberNames);
    }

    [Fact]
    public void EmptySurface_ReturnsOneMessagePerField()
    {
        var results = Validate(new RegistrationSurface());

        Assert.Equal(2, results.Count);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-3)]
    [InlineData(1001)]
    public void LengthOutOfRange_IsRejected(double length)
    {
        var results = Validate(new RegistrationSurface { Length = length, Width = 4 });

        var error = Assert.Single(results);
        Assert.Equal("La longueur doit être comprise entre 0.1 et 1000 m.", error.ErrorMessage);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-3)]
    [InlineData(1001)]
    public void WidthOutOfRange_IsRejected(double width)
    {
        var results = Validate(new RegistrationSurface { Length = 5, Width = width });

        var error = Assert.Single(results);
        Assert.Equal("La largeur doit être comprise entre 0.1 et 1000 m.", error.ErrorMessage);
    }

    [Theory]
    [InlineData(5, 4, 20)]
    [InlineData(2.5, 4, 10)]
    [InlineData(1.111, 3, 3.33)]
    public void Surface_IsLengthTimesWidth(double length, double width, double expectedSurface)
    {
        var surface = new RegistrationSurface { Length = length, Width = width };

        Assert.Equal(expectedSurface, surface.Surface);
    }

    [Fact]
    public void Surface_IsNullWhileADimensionIsMissing()
    {
        var surface = new RegistrationSurface { Length = 5 };

        Assert.Null(surface.Surface);
    }
}
