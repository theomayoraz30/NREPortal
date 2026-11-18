using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using NREPortal.Web.Models;
using NREPortal.Web.Services;

namespace NREPortal.Web.Pages.Installation
{
    // "Type d'installation" step of the registration wizard (US-37): the owner chooses the energy type
    // and, for a solar installation, the integration and PV cell types.
    public class InstallationTypeModel : PageModel
    {
        [BindProperty]
        public RegistrationInstallationType Installation { get; set; } = new();

        public void OnGet()
        {
            // Show the choices already made when the owner comes back to this step.
            Installation = HttpContext.Session.GetRegistrationDraft().InstallationType ?? new RegistrationInstallationType();
        }

        public IActionResult OnPost()
        {
            // When no radio button is checked the browser sends nothing and model binding skips validation,
            // so the rules are run again explicitly.
            ModelState.Clear();
            TryValidateModel(Installation, nameof(Installation));

            // A missing choice keeps the owner on this step with a message.
            if (!ModelState.IsValid)
            {
                return Page();
            }

            SaveInDraft();
            return RedirectToPage("/Installation/Orientation");
        }

        // "Previous" keeps the choices made so far, even incomplete, without validating them.
        public IActionResult OnPostPrevious()
        {
            SaveInDraft();
            return RedirectToPage("/Installation/Location");
        }

        private void SaveInDraft()
        {
            // The PV characteristics only belong to a solar installation.
            if (Installation.EnergyType != EnergyType.Solar)
            {
                Installation.IntegrationType = null;
                Installation.PvCellType = null;
            }

            var draft = HttpContext.Session.GetRegistrationDraft();
            draft.InstallationType = Installation;
            HttpContext.Session.SetRegistrationDraft(draft);
        }
    }
}
