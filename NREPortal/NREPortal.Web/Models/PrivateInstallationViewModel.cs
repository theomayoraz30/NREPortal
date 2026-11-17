namespace NREPortal.Web.Models;

// Saved private installation mirroring the API response, shown on the confirmation page.
public class PrivateInstallationViewModel
{
    public int Id { get; set; }
    // 7-digit number the owner keeps as proof of the registration (US-40).
    public string RegistrationNumber { get; set; } = string.Empty;
    public string EnergyType { get; set; } = string.Empty;
    public double SurfaceM2 { get; set; }
    // Null when the installation is not solar.
    public double? PowerKw { get; set; }
    public double? YearlyProductionKwh { get; set; }
    public DateTime DeclaredAt { get; set; }
}
