namespace NREPortal.DAL.Entities;

// Private installation declared by its owner with the registration wizard (US-39).
public class PrivateInstallation
{
    public int PrivateInstallationId { get; set; }

    // 7-digit number given to the owner as proof of the registration (US-40).
    // Nullable so installations saved before US-40 keep working.
    public string? RegistrationNumber { get; set; }

    // Address of the installation ("Localisation" step).
    public string Street { get; set; } = string.Empty;
    public string Number { get; set; } = string.Empty;
    public string PostalCode { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;

    // Energy type and, for a solar installation, the PV characteristics ("Type d'installation" step).
    public string EnergyType { get; set; } = string.Empty;
    public string? IntegrationType { get; set; }
    public string? PvCellType { get; set; }

    // Orientation in degrees, South = 0°, and roof tilt in degrees ("Orientation" step).
    public double AzimuthDeg { get; set; }
    public double TiltDeg { get; set; }

    // Dimensions in meters and surface in m² ("Surface" step).
    public double LengthM { get; set; }
    public double WidthM { get; set; }
    public double SurfaceM2 { get; set; }

    // Power and estimated yearly production, only calculated for a solar installation.
    public double? PowerKw { get; set; }
    public double? YearlyProductionKwh { get; set; }

    public DateTime DeclaredAt { get; set; }
}
