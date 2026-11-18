using System.ComponentModel.DataAnnotations;
using NREPortal.Web.Models;

namespace NREPortal.Web.Tests;

// Validation rules of the "Localisation" step of the registration wizard (US-36).
public class RegistrationLocationTests
{
    private static RegistrationLocation ValidLocation() => new()
    {
        Street = "Rue du Rhône",
        Number = "12",
        PostalCode = "1950",
        City = "Sion"
    };

    // Runs the same data annotation checks as the page does when "Next" is clicked.
    private static List<ValidationResult> Validate(RegistrationLocation location)
    {
        var results = new List<ValidationResult>();
        Validator.TryValidateObject(location, new ValidationContext(location), results, validateAllProperties: true);
        return results;
    }

    [Fact]
    public void CompleteAddress_IsValid()
    {
        var results = Validate(ValidLocation());

        Assert.Empty(results);
    }

    [Theory]
    [InlineData(nameof(RegistrationLocation.Street), "Le champ « Rue » est obligatoire.")]
    [InlineData(nameof(RegistrationLocation.Number), "Le champ « No » est obligatoire.")]
    [InlineData(nameof(RegistrationLocation.PostalCode), "Le champ « NPA » est obligatoire.")]
    [InlineData(nameof(RegistrationLocation.City), "Le champ « Localité » est obligatoire.")]
    public void MissingField_ReturnsMessageNamingThatField(string field, string expectedMessage)
    {
        var location = ValidLocation();
        typeof(RegistrationLocation).GetProperty(field)!.SetValue(location, null);

        var results = Validate(location);

        var error = Assert.Single(results);
        Assert.Equal(expectedMessage, error.ErrorMessage);
        Assert.Contains(field, error.MemberNames);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void BlankStreet_IsRejected(string street)
    {
        var location = ValidLocation();
        location.Street = street;

        var results = Validate(location);

        Assert.Contains(results, r => r.MemberNames.Contains(nameof(RegistrationLocation.Street)));
    }

    [Fact]
    public void EmptyAddress_ReturnsOneMessagePerField()
    {
        var results = Validate(new RegistrationLocation());

        Assert.Equal(4, results.Count);
    }

    [Theory]
    [InlineData("19")]
    [InlineData("19500")]
    [InlineData("ABCD")]
    [InlineData("19 0")]
    public void InvalidPostalCode_IsRejected(string postalCode)
    {
        var location = ValidLocation();
        location.PostalCode = postalCode;

        var results = Validate(location);

        var error = Assert.Single(results);
        Assert.Equal("Le NPA doit contenir 4 chiffres.", error.ErrorMessage);
    }

    [Theory]
    [InlineData("1950")]
    [InlineData("3900")]
    public void FourDigitPostalCode_IsAccepted(string postalCode)
    {
        var location = ValidLocation();
        location.PostalCode = postalCode;

        var results = Validate(location);

        Assert.Empty(results);
    }
}
