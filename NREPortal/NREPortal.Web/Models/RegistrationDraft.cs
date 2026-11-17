namespace NREPortal.Web.Models;

// Answers of the registration wizard kept between steps until the declaration is submitted.
// Each step adds its own part (installation type, orientation and surface come with the next stories).
public class RegistrationDraft
{
    public RegistrationLocation? Location { get; set; }

    public RegistrationInstallationType? InstallationType { get; set; }

    public RegistrationOrientation? Orientation { get; set; }
}
