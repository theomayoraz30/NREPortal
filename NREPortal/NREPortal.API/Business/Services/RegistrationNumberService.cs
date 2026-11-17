using Microsoft.EntityFrameworkCore;
using NREPortal.API.Business.Interfaces;
using NREPortal.DAL;

namespace NREPortal.API.Business.Services;

// Draws random 7-digit registration numbers until one is not used yet.
// A random number cannot be guessed from the previous one, unlike the database id.
public class RegistrationNumberService : IRegistrationNumberService
{
    public const int MinNumber = 1_000_000;
    public const int MaxNumber = 9_999_999;

    private readonly NREPortalContext _context;

    public RegistrationNumberService(NREPortalContext context)
    {
        _context = context;
    }

    public async Task<string> GenerateUniqueAsync()
    {
        string number;
        do
        {
            number = Generate(Random.Shared);
        }
        while (await _context.PrivateInstallations.AnyAsync(i => i.RegistrationNumber == number));

        return number;
    }

    // Between 1'000'000 and 9'999'999, so the number always has 7 digits and never starts with 0.
    public static string Generate(Random random)
        => random.Next(MinNumber, MaxNumber + 1).ToString();
}
