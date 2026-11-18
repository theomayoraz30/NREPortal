using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using NREPortal.Web.Models;

namespace NREPortal.Web.Pages.Installation
{
    // Shown after the declaration is saved (US-39), with the surface and production calculated by the API.
    public class ConfirmationModel : PageModel
    {
        public PrivateInstallationViewModel Installation { get; private set; } = new();

        public IActionResult OnGet()
        {
            // The saved installation is only passed once by the "Surface" step; without it, the wizard starts again.
            if (TempData["SavedInstallation"] is not string json)
            {
                return RedirectToPage("/Installation/Location");
            }

            Installation = JsonSerializer.Deserialize<PrivateInstallationViewModel>(json)!;
            return Page();
        }
    }
}
