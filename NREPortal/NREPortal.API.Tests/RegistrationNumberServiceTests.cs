using NREPortal.API.Business.Services;

namespace NREPortal.API.Tests;

// Format of the registration number given to the owner once the declaration is saved (US-40).
public class RegistrationNumberServiceTests
{
    [Fact]
    public void Generate_ReturnsSevenDigits()
    {
        var number = RegistrationNumberService.Generate(new Random(1));

        Assert.Matches(@"^\d{7}$", number);
    }

    [Fact]
    public void Generate_NeverStartsWithZero()
    {
        var random = new Random(2);

        for (var i = 0; i < 1000; i++)
        {
            Assert.NotEqual('0', RegistrationNumberService.Generate(random)[0]);
        }
    }

    [Fact]
    public void Generate_StaysBetweenMinAndMax()
    {
        var random = new Random(3);

        for (var i = 0; i < 1000; i++)
        {
            var number = int.Parse(RegistrationNumberService.Generate(random));
            Assert.InRange(number, RegistrationNumberService.MinNumber, RegistrationNumberService.MaxNumber);
        }
    }

    [Fact]
    public void Generate_GivesDifferentNumbers()
    {
        var random = new Random(4);

        var numbers = Enumerable.Range(0, 100).Select(_ => RegistrationNumberService.Generate(random)).ToList();

        // With 9 million possible numbers, 100 draws are almost never the same.
        Assert.True(numbers.Distinct().Count() > 95);
    }

    [Fact]
    public async Task GenerateUniqueAsync_ReturnsANumberNotYetInTheDatabase()
    {
        using var database = new TestDatabase();

        var number = await new RegistrationNumberService(database.Context).GenerateUniqueAsync();

        Assert.Matches(@"^\d{7}$", number);
        Assert.DoesNotContain(database.Context.PrivateInstallations, i => i.RegistrationNumber == number);
    }
}
