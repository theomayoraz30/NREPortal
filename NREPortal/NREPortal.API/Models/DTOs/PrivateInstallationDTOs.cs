using System.ComponentModel.DataAnnotations;

namespace NREPortal.API.Models.DTOs;

// Full declaration of a private installation sent by the registration wizard (US-39).
// The surface, power and production are not sent: the API calculates them.
public class CreatePrivateInstallationDTO
{
    [Required, StringLength(100)]
    public string Street { get; set; } = string.Empty;

    [Required, StringLength(10)]
    public string Number { get; set; } = string.Empty;

    [Required, RegularExpression(@"^\d{4}$")]
    public string PostalCode { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string City { get; set; } = string.Empty;

    // Wind, Solar, Biogas or MiniHydro.
    [Required]
    public string EnergyType { get; set; } = string.Empty;

    // Only for a solar installation: Added or Integrated, Polycrystalline or Monocrystalline.
    public string? IntegrationType { get; set; }
    public string? PvCellType { get; set; }

    // Orientation in degrees: South = 0°, East = -90°, West = +90°.
    [Range(-180, 180)]
    public double AzimuthDeg { get; set; }

    // Roof tilt in degrees: 0° = flat, 90° = vertical.
    [Range(0, 90)]
    public double TiltDeg { get; set; }

    // Dimensions of the installation in meters.
    [Range(0.1, 1000)]
    public double LengthM { get; set; }

    [Range(0.1, 1000)]
    public double WidthM { get; set; }
}

// Saved private installation sent back to the Web, with the calculated surface, power and production.
public class PrivateInstallationDTO
{
    public int Id { get; set; }
    // 7-digit number shown to the owner on the confirmation page.
    public string RegistrationNumber { get; set; } = string.Empty;
    public string EnergyType { get; set; } = string.Empty;
    public double SurfaceM2 { get; set; }
    // Null when the installation is not solar.
    public double? PowerKw { get; set; }
    public double? YearlyProductionKwh { get; set; }
    public DateTime DeclaredAt { get; set; }
}
