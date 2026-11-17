using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using NREPortal.Web.Models;
using NREPortal.Web.Services;

namespace NREPortal.Web.Pages.Installation
{
    // "Surface" step of the registration wizard (US-39): the owner enters the length and width of the installation,
    // sees the surface, then saves the whole declaration through the API.
    public class SurfaceModel : PageModel
    {
        private readonly IPrivateInstallationService _privateInstallationService;

        public SurfaceModel(IPrivateInstallationService privateInstallationService)
        {
            _privateInstallationService = privateInstallationService;
        }

        [BindProperty]
        public RegistrationSurface Surface { get; set; } = new();

        // Message shown when the declaration cannot be saved (previous steps missing or API unavailable).
        public string? SubmitError { get; private set; }

        public void OnGet()
        {
            // Show the dimensions already entered when the owner comes back to this step.
            Surface = HttpContext.Session.GetRegistrationDraft().Surface ?? new RegistrationSurface();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            // A missing or invalid dimension keeps the owner on this step with a message for each field.
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var draft = SaveInDraft();

            if (draft.Location is null || draft.InstallationType?.EnergyType is null || draft.Orientation?.Azimuth is null || draft.Orientation.Tilt is null)
            {
                SubmitError = "Veuillez d'abord compléter les étapes « Localisation », « Type d'installation » et « Orientation ».";
                return Page();
            }

            var installation = await _privateInstallationService.SubmitAsync(draft);
            if (installation is null)
            {
                // The answers stay in the session, so the owner can try again later.
                SubmitError = "Votre déclaration n'a pas pu être enregistrée. Veuillez réessayer plus tard.";
                return Page();
            }

            // The declaration is saved: the wizard starts empty next time.
            HttpContext.Session.SetRegistrationDraft(new RegistrationDraft());
            TempData["SavedInstallation"] = JsonSerializer.Serialize(installation);
            return RedirectToPage("/Installation/Confirmation");
        }

        // "Previous" keeps the dimensions entered so far, even incomplete, without validating them.
        public IActionResult OnPostPrevious()
        {
            SaveInDraft();
            return RedirectToPage("/Installation/Orientation");
        }

        private RegistrationDraft SaveInDraft()
        {
            var draft = HttpContext.Session.GetRegistrationDraft();
            draft.Surface = Surface;
            HttpContext.Session.SetRegistrationDraft(draft);
            return draft;
        }
    }
}
