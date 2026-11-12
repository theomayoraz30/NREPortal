using System.ComponentModel.DataAnnotations;

namespace NREPortal.Web.Models;

public class RegistrationLocation
{
    [Display(Name = "Rue")]
    [Required(ErrorMessage = "Le champ « Rue » est obligatoire.")]
    [StringLength(100)]
    public string? Street { get; set; }

    [Display(Name = "No")]
    [Required(ErrorMessage = "Le champ « No » est obligatoire.")]
    [StringLength(10)]
    public string? Number { get; set; }

    // Swiss postal codes have exactly four digits.
    [Display(Name = "NPA")]
    [Required(ErrorMessage = "Le champ « NPA » est obligatoire.")]
    [RegularExpression(@"^\d{4}$", ErrorMessage = "Le NPA doit contenir 4 chiffres.")]
    public string? PostalCode { get; set; }

    [Display(Name = "Localité")]
    [Required(ErrorMessage = "Le champ « Localité » est obligatoire.")]
    [StringLength(100)]
    public string? City { get; set; }
}
