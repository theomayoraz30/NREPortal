using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using NREPortal.Web.Models;
using NREPortal.Web.Services;

namespace NREPortal.Web.Pages.Installation
{
    // "Orientation" step of the registration wizard (US-38): the owner enters the azimuth and the tilt of the installation.
    public class OrientationModel : PageModel
    {
        [BindProperty]
        public RegistrationOrientation Orientation { get; set; } = new();

        public void OnGet()
        {
            // Show the values already entered when the owner comes back to this step.
            Orientation = HttpContext.Session.GetRegistrationDraft().Orientation ?? new RegistrationOrientation();
        }

        public IActionResult OnPost()
        {
            // A missing or out-of-range value keeps the owner on this step with a message for each field.
            if (!ModelState.IsValid)
            {
                return Page();
            }

            SaveInDraft();
            return RedirectToPage("/Installation/Surface");
        }

        // "Previous" keeps the values entered so far, even incomplete, without validating them.
        public IActionResult OnPostPrevious()
        {
            SaveInDraft();
            return RedirectToPage("/Installation/InstallationType");
        }

        private void SaveInDraft()
        {
            var draft = HttpContext.Session.GetRegistrationDraft();
            draft.Orientation = Orientation;
            HttpContext.Session.SetRegistrationDraft(draft);
        }
    }
}
