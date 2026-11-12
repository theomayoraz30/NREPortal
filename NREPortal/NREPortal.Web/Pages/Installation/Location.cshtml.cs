using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using NREPortal.Web.Models;

namespace NREPortal.Web.Pages.Installation
{
    // "Localisation" step of the registration wizard (US-36): the owner enters the installation's address.
    public class LocationModel : PageModel
    {
        [BindProperty]
        public RegistrationLocation Location { get; set; } = new();

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            // A missing or invalid field keeps the owner on this step with a message for each field.
            return Page();
        }
    }
}
