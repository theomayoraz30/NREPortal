using System.ComponentModel.DataAnnotations;

namespace NREPortal.Web.Models;

public enum EnergyType
{
    [Display(Name = "Eolien")]
    Wind,

    [Display(Name = "Photovoltaïque")]
    Solar,

    [Display(Name = "Bio-gaz")]
    Biogas,

    [Display(Name = "Mini-hydraulique")]
    MiniHydro
}

public enum IntegrationType
{
    [Display(Name = "Ajoutée")]
    Added,

    [Display(Name = "Intégrée")]
    Integrated
}

public enum PvCellType
{
    [Display(Name = "Polychristallin")]
    Polycrystalline,

    [Display(Name = "Monochristallin")]
    Monocrystalline
}

// Answers of the "Type d'installation" step of the registration wizard (US-37).
// The integration and PV cell types only apply to solar installations, where they are required.
public class RegistrationInstallationType : IValidatableObject
{
    [Display(Name = "Energie renouvelable")]
    [Required(ErrorMessage = "Veuillez choisir un type d'énergie renouvelable.")]
    public EnergyType? EnergyType { get; set; }

    [Display(Name = "Type d'intégration")]
    public IntegrationType? IntegrationType { get; set; }

    [Display(Name = "Type de cellules PV")]
    public PvCellType? PvCellType { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (EnergyType != Models.EnergyType.Solar)
        {
            yield break;
        }

        if (IntegrationType is null)
        {
            yield return new ValidationResult("Veuillez choisir le type d'intégration.", new[] { nameof(IntegrationType) });
        }

        if (PvCellType is null)
        {
            yield return new ValidationResult("Veuillez choisir le type de cellules PV.", new[] { nameof(PvCellType) });
        }
    }
}
