using Microsoft.AspNetCore.Mvc.RazorPages;
using Moq;
using NREPortal.Web.Models;
using NREPortal.Web.Pages.Installation;
using NREPortal.Web.Services;
using static NREPortal.Web.Tests.PageSetup;

namespace NREPortal.Web.Tests;

// Navigation and error handling of the registration wizard (US-36 to US-40).
public class WizardPageTests
{
    private readonly FakeSession _session = new();
    private readonly Mock<IPrivateInstallationService> _api = new();

    private static RegistrationDraft CompleteDraft() => new()
    {
        Location = new() { Street = "Rue de l'Industrie", Number = "23", PostalCode = "1950", City = "Sion" },
        InstallationType = new() { EnergyType = EnergyType.Wind },
        Orientation = new() { Azimuth = 0, Tilt = 30 }
    };

    private SurfaceModel SurfacePage()
    {
        var page = new SurfaceModel(_api.Object).WithContext(_session);
        page.Surface = new RegistrationSurface { Length = 8, Width = 5 };
        return page;
    }

    [Fact]
    public async Task Save_CompleteDeclaration_GoesToConfirmationAndEmptiesTheDraft()
    {
        _session.SetRegistrationDraft(CompleteDraft());
        _api.Setup(a => a.SubmitAsync(It.IsAny<RegistrationDraft>()))
            .ReturnsAsync(new PrivateInstallationViewModel { RegistrationNumber = "1234567" });
        var page = SurfacePage();

        var result = await page.OnPostAsync();

        AssertRedirectsTo(result, "/Installation/Confirmation");
        Assert.Contains("1234567", (string)page.TempData["SavedInstallation"]!);
        Assert.Null(_session.GetRegistrationDraft().Location);
    }

    [Fact]
    public async Task Save_ApiUnavailable_ShowsAnErrorAndKeepsTheAnswers()
    {
        _session.SetRegistrationDraft(CompleteDraft());
        _api.Setup(a => a.SubmitAsync(It.IsAny<RegistrationDraft>())).ReturnsAsync((PrivateInstallationViewModel?)null);
        var page = SurfacePage();

        var result = await page.OnPostAsync();

        Assert.IsType<PageResult>(result);
        Assert.NotNull(page.SubmitError);
        Assert.Equal("Sion", _session.GetRegistrationDraft().Location?.City);
    }

    [Fact]
    public async Task Save_PreviousStepsSkipped_NeverCallsTheApi()
    {
        var page = SurfacePage();

        await page.OnPostAsync();

        Assert.NotNull(page.SubmitError);
        _api.Verify(a => a.SubmitAsync(It.IsAny<RegistrationDraft>()), Times.Never);
    }

    [Fact]
    public async Task Save_InvalidDimensions_StaysOnThePage()
    {
        var page = SurfacePage();
        page.ModelState.AddModelError("Surface.Length", "required");

        Assert.IsType<PageResult>(await page.OnPostAsync());
        _api.Verify(a => a.SubmitAsync(It.IsAny<RegistrationDraft>()), Times.Never);
    }

    [Fact]
    public void Location_ValidAddress_IsKeptWhenTheOwnerComesBack()
    {
        var page = new LocationModel().WithContext(_session);
        page.Location = CompleteDraft().Location!;

        AssertRedirectsTo(page.OnPost(), "/Installation/InstallationType");

        var comingBack = new LocationModel().WithContext(_session);
        comingBack.OnGet();
        Assert.Equal("Sion", comingBack.Location.City);
    }

    [Fact]
    public void InstallationType_NotSolar_DropsThePvChoices()
    {
        var page = new InstallationTypeModel().WithContext(_session);
        page.Installation = new() { EnergyType = EnergyType.Wind, PvCellType = PvCellType.Monocrystalline };

        AssertRedirectsTo(page.OnPost(), "/Installation/Orientation");

        Assert.Null(_session.GetRegistrationDraft().InstallationType!.PvCellType);
    }

    // The browser sends nothing when no radio button is checked: the page must still refuse.
    [Fact]
    public void InstallationType_NothingChosen_StaysOnThePage()
    {
        var page = new InstallationTypeModel().WithContext(_session);

        Assert.IsType<PageResult>(page.OnPost());
        Assert.False(page.ModelState.IsValid);
    }

    [Fact]
    public void Orientation_ValidAngles_GoToTheSurfaceStep()
    {
        var page = new OrientationModel().WithContext(_session);
        page.Orientation = new() { Azimuth = -90, Tilt = 30 };

        AssertRedirectsTo(page.OnPost(), "/Installation/Surface");

        Assert.Equal(-90, _session.GetRegistrationDraft().Orientation!.Azimuth);
    }

    [Fact]
    public void Previous_GoesBackOneStepAndKeepsIncompleteAnswers()
    {
        AssertRedirectsTo(SurfacePage().OnPostPrevious(), "/Installation/Orientation");
        AssertRedirectsTo(new OrientationModel().WithContext(_session).OnPostPrevious(), "/Installation/InstallationType");
        AssertRedirectsTo(new InstallationTypeModel().WithContext(_session).OnPostPrevious(), "/Installation/Location");

        Assert.Equal(8, _session.GetRegistrationDraft().Surface!.Length);
    }

    [Fact]
    public void ComingBackToAStep_ShowsTheSavedAnswers()
    {
        var draft = CompleteDraft();
        draft.Surface = new() { Length = 8, Width = 5 };
        _session.SetRegistrationDraft(draft);
        var type = new InstallationTypeModel().WithContext(_session);
        var orientation = new OrientationModel().WithContext(_session);
        var surface = new SurfaceModel(_api.Object).WithContext(_session);

        type.OnGet();
        orientation.OnGet();
        surface.OnGet();

        Assert.Equal(EnergyType.Wind, type.Installation.EnergyType);
        Assert.Equal(30, orientation.Orientation.Tilt);
        Assert.Equal(40, surface.Surface.Surface);
    }

    [Fact]
    public void Confirmation_OpenedDirectly_RestartsTheWizard()
        => AssertRedirectsTo(new ConfirmationModel().WithContext().OnGet(), "/Installation/Location");

    [Fact]
    public void Confirmation_AfterSaving_ShowsTheRegistrationNumber()
    {
        var page = new ConfirmationModel().WithContext();
        page.TempData["SavedInstallation"] = """{"RegistrationNumber":"1234567"}""";

        Assert.IsType<PageResult>(page.OnGet());
        Assert.Equal("1234567", page.Installation.RegistrationNumber);
    }
}
