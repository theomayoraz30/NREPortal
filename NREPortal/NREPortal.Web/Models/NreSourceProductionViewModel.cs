namespace NREPortal.Web.Models;

// Production of one NRE source in kWh, mirroring the API comparison response.
public class NreSourceProductionViewModel
{
    public string Slug { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public double ProductionKwh { get; set; }
}
