namespace NREPortal.Web.Models;

// NRE installation mirroring the API response (map of the NER page).
public class NreInstallationViewModel
{
    public string Name { get; set; } = string.Empty;
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public string SourceSlug { get; set; } = string.Empty;
    public string SourceName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateOnly LastUpdate { get; set; }
}
