namespace NREPortal.API.Business.Interfaces;

// Gives each declared private installation its own registration number (US-40).
public interface IRegistrationNumberService
{
    // A 7-digit number that no saved installation uses yet.
    Task<string> GenerateUniqueAsync();
}
