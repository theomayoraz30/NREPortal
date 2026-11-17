using System.ComponentModel.DataAnnotations;

namespace NREPortal.Web.Models;

// Answers of the "Orientation" step of the registration wizard (US-38), in degrees.
public class RegistrationOrientation
{
    // Direction the installation faces, measured from the south: 0° = south, -90° = east, +90° = west, ±180° = north.
    [Display(Name = "Orientation du champ (azimut) [°]")]
    [Required(ErrorMessage = "Le champ « Orientation » est obligatoire.")]
    [Range(-180, 180, ErrorMessage = "L'orientation doit être comprise entre -180° et +180° (Sud = 0°).")]
    public double? Azimuth { get; set; }

    // Angle of the roof: 0° = flat, 90° = vertical.
    [Display(Name = "Inclinaison de la toiture [°]")]
    [Required(ErrorMessage = "Le champ « Inclinaison » est obligatoire.")]
    [Range(0, 90, ErrorMessage = "L'inclinaison doit être comprise entre 0° et 90°.")]
    public double? Tilt { get; set; }
}
