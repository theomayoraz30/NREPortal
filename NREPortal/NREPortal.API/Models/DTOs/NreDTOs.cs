namespace NREPortal.API.Models.DTOs;

// Public shape of an NRE source sent to clients (icons panel, source pages).
public class NreSourceDTO
{
    public string Slug { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
}

// Production of one NRE source in kWh, used by the comparison bar chart.
public class NreSourceProductionDTO
{
    public string Slug { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public double ProductionKwh { get; set; }
}

// NRE installation shown on the map of the NER page and in its info window.
public class NreInstallationDTO
{
    public string Name { get; set; } = string.Empty;
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    // Slug and name of the source: the slug picks the map icon, the name is the type in the info window.
    public string SourceSlug { get; set; } = string.Empty;
    public string SourceName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateOnly LastUpdate { get; set; }
}
