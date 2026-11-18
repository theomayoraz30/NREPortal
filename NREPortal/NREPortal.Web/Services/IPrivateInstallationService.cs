using NREPortal.Web.Models;

namespace NREPortal.Web.Services;

// Web contract for sending the declaration of a private installation to NREPortal.API.
public interface IPrivateInstallationService
{
    // Returns the saved installation, or null when the API cannot be reached or refuses the declaration.
    Task<PrivateInstallationViewModel?> SubmitAsync(RegistrationDraft draft);
}
