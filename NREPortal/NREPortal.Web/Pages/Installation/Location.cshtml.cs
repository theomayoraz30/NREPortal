using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using NREPortal.Web.Models;
using NREPortal.Web.Services;

namespace NREPortal.Web.Pages.Installation
{
    // "Localisation" step of the registration wizard (US-36): the owner enters the installation's address.
    public class LocationModel : PageModel
    {
        [BindProperty]
        public RegistrationLocation Location { get; set; } = new();

        public void OnGet()
        {
            // Show the address already entered when the owner comes back to this step.
            Location = HttpContext.Session.GetRegistrationDraft().Location ?? new RegistrationLocation();
        }

        public IActionResult OnPost()
        {
            // A missing or invalid field keeps the owner on this step with a message for each field.
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var draft = HttpContext.Session.GetRegistrationDraft();
            draft.Location = Location;
            HttpContext.Session.SetRegistrationDraft(draft);

            return RedirectToPage("/Installation/InstallationType");
        }
    }
}
