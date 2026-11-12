using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using NREPortal.Web.Models;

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
        }

        public IActionResult OnPost()
        {
            // When no radio button is checked the browser sends nothing and model binding skips validation,
            // so the rules are run again explicitly.
            ModelState.Clear();
            TryValidateModel(Installation, nameof(Installation));

            // A missing choice keeps the owner on this step with a message.
            return Page();
        }
    }
}
