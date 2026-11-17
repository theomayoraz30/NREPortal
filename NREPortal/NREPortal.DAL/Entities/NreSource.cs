namespace NREPortal.DAL.Entities;

// New renewable energy source (PV, mini-hydro, wind, biogas) presented on the NRE pages.
public class NreSource
{
    public int NreSourceId { get; set; }
    // Slug is the URL segment of the source page (/ner/{slug}).
    public string Slug { get; set; } = string.Empty;
    // Name is the title of the source page.
    public string Name { get; set; } = string.Empty;
    // Label is the short text displayed under the source icon.
    public string Label { get; set; } = string.Empty;

    public ICollection<NreProduction> Productions { get; set; } = new List<NreProduction>();
    public ICollection<NreInstallation> Installations { get; set; } = new List<NreInstallation>();
}
