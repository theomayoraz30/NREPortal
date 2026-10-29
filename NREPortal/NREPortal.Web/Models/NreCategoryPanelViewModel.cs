namespace NREPortal.Web.Models;

// Data of the panel showing the 4 NRE source icons.
public class NreCategoryPanelViewModel
{
    // Panel title: "Détail nouvelles ER" on the NER page, "Nouvelles ER" on the source pages.
    public string Title { get; set; } = string.Empty;
    public IReadOnlyList<NreSourceViewModel> Sources { get; set; } = Array.Empty<NreSourceViewModel>();
    // Slug of the source page being displayed, whose icon is not a link. Null on the NER page.
    public string? CurrentSlug { get; set; }
}
