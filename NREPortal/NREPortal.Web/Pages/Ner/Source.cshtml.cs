using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using NREPortal.Web.Models;
using NREPortal.Web.Services;

namespace NREPortal.Web.Pages.Ner
{
    // Page of one NRE source (/ner/{slug}). The same page serves the 4 sources:
    // only the source and its data change (US-08 to US-11).
    public class SourceModel : PageModel
    {
        private readonly INreService _nreService;

        public SourceModel(INreService nreService)
        {
            _nreService = nreService;
        }

        public NreSourceViewModel Source { get; private set; } = new();

        public IReadOnlyList<NreSourceViewModel> Sources { get; private set; } = Array.Empty<NreSourceViewModel>();

        // True when the API could not be reached, so the page shows a message instead of failing.
        public bool ApiUnavailable { get; private set; }

        public async Task<IActionResult> OnGetAsync(string slug)
        {
            var sources = await _nreService.GetSourcesAsync();
            if (sources is null)
            {
                ApiUnavailable = true;
                return Page();
            }

            // The slug is checked against the sources of the API: unknown slug, unknown page.
            var source = sources.FirstOrDefault(s => s.Slug == slug);
            if (source is null)
            {
                return NotFound();
            }

            Sources = sources;
            Source = source;
            return Page();
        }
    }
}
