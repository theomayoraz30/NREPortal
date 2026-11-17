using System.ComponentModel.DataAnnotations;

namespace NREPortal.Web.Models;

// Answers of the "Surface" step of the registration wizard (US-39): dimensions of the installation in meters.
public class RegistrationSurface
{
    [Display(Name = "Longueur [m]")]
    [Required(ErrorMessage = "Le champ « Longueur » est obligatoire.")]
    [Range(0.1, 1000, ErrorMessage = "La longueur doit être comprise entre 0.1 et 1000 m.")]
    public double? Length { get; set; }

    [Display(Name = "Largeur [m]")]
    [Required(ErrorMessage = "Le champ « Largeur » est obligatoire.")]
    [Range(0.1, 1000, ErrorMessage = "La largeur doit être comprise entre 0.1 et 1000 m.")]
    public double? Width { get; set; }

    // Surface in m², shown to the owner; null while a dimension is missing.
    public double? Surface => Length is null || Width is null ? null : Math.Round(Length.Value * Width.Value, 2);
}
