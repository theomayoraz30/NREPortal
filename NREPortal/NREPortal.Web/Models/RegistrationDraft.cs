namespace NREPortal.Web.Models;

// Answers of the registration wizard kept between steps until the declaration is submitted.
// Each step adds its own part; the "Surface" step sends the whole draft to the API.
public class RegistrationDraft
{
    public RegistrationLocation? Location { get; set; }

    public RegistrationInstallationType? InstallationType { get; set; }

    public RegistrationOrientation? Orientation { get; set; }

    public RegistrationSurface? Surface { get; set; }
}
