namespace NREPortal.Web.Models;

// Saved private installation mirroring the API response, shown on the confirmation page.
public class PrivateInstallationViewModel
{
    public int Id { get; set; }
    public string EnergyType { get; set; } = string.Empty;
    public double SurfaceM2 { get; set; }
    // Null when the installation is not solar.
    public double? PowerKw { get; set; }
    public double? YearlyProductionKwh { get; set; }
    public DateTime DeclaredAt { get; set; }
}
