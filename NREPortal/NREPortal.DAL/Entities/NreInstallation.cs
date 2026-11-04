namespace NREPortal.DAL.Entities;

// NRE installation shown on the map of the NRE page.
public class NreInstallation
{
    public int NreInstallationId { get; set; }
    // Energy type of the installation.
    public int NreSourceId { get; set; }
    public string Name { get; set; } = string.Empty;
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public string Description { get; set; } = string.Empty;
    public DateOnly LastUpdate { get; set; }

    public NreSource NreSource { get; set; } = null!;
}
