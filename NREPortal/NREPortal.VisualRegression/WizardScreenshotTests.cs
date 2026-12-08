using System.Runtime.CompilerServices;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Playwright;

namespace NREPortal.VisualRegression;

// The Web application on a real port, and one headless browser shared by the tests.
public sealed class BrowserFixture : IAsyncLifetime
{
    private readonly WebApplicationFactory<NREPortal.Web.Pages.IndexModel> _web = new();
    private IPlaywright _playwright = null!;

    public IBrowser Browser { get; private set; } = null!;
    public Uri BaseUrl { get; private set; } = null!;

    public async Task InitializeAsync()
    {
        _web.UseKestrel(0);
        _web.StartServer();
        BaseUrl = _web.ClientOptions.BaseAddress;
        _playwright = await Playwright.CreateAsync();
        Browser = await _playwright.Chromium.LaunchAsync();
    }

    public async Task DisposeAsync()
    {
        await Browser.DisposeAsync();
        _playwright.Dispose();
        await _web.DisposeAsync();
    }
}

// Compares each wizard template with an approved screenshot. The wizard pages need no API.
public class WizardScreenshotTests(BrowserFixture app) : IClassFixture<BrowserFixture>
{
    [Theory]
    [InlineData("location")]
    [InlineData("type")]
    [InlineData("orientation")]
    [InlineData("surface")]
    public async Task WizardStep_LooksAsApproved(string step)
    {
        var page = await OpenAsync($"installation/{step}");

        await AssertLooksLikeAsync(page, step);
    }

    [Fact]
    public async Task EmptyAddress_ShowsTheErrorMessagesAsApproved()
    {
        var page = await OpenAsync("installation/location");

        await page.GetByRole(AriaRole.Button, new() { Name = "Étape suivante" }).ClickAsync();
        await page.GetByRole(AriaRole.Alert).WaitForAsync();

        await AssertLooksLikeAsync(page, "location-errors");
    }

    private async Task<IPage> OpenAsync(string path)
    {
        var page = await app.Browser.NewPageAsync(new() { ViewportSize = new() { Width = 1280, Height = 800 } });
        var response = await page.GotoAsync(new Uri(app.BaseUrl, path).ToString(), new() { WaitUntil = WaitUntilState.NetworkIdle });
        Assert.True(response!.Ok, $"{path} answered {response.Status}");
        return page;
    }

    // A missing or different baseline fails the test: a person has to look at the new image and accept it.
    private static async Task AssertLooksLikeAsync(IPage page, string name, [CallerFilePath] string sourceFile = "")
    {
        var folder = Path.Combine(Path.GetDirectoryName(sourceFile)!, "Baselines");
        var baseline = Path.Combine(folder, $"{name}.png");
        var actual = Path.Combine(folder, $"{name}.actual.png");
        var screenshot = await page.ScreenshotAsync(new() { FullPage = true, Animations = ScreenshotAnimations.Disabled, Caret = ScreenshotCaret.Hide });

        Directory.CreateDirectory(folder);
        var different = File.Exists(baseline) ? await CountDifferentPixelsAsync(page, File.ReadAllBytes(baseline), screenshot) : -1;
        // A few pixels of anti-aliasing noise are accepted.
        if (different is >= 0 and <= 100)
        {
            File.Delete(actual);
            return;
        }

        File.WriteAllBytes(actual, screenshot);
        Assert.Fail(different < 0
            ? $"No approved image or another size. Check {actual} and rename it to {name}.png."
            : $"{different} pixels differ. Compare {actual} with {name}.png.");
    }

    // The browser decodes both images itself, so no image library is needed. -1 means the sizes differ.
    private static Task<int> CountDifferentPixelsAsync(IPage page, byte[] expected, byte[] actual) =>
        page.EvaluateAsync<int>(
            """
            async ([a, b]) => {
              const load = async (data) => createImageBitmap(await (await fetch('data:image/png;base64,' + data)).blob());
              const [x, y] = [await load(a), await load(b)];
              if (x.width !== y.width || x.height !== y.height) return -1;
              const pixels = (image) => {
                const context = new OffscreenCanvas(image.width, image.height).getContext('2d');
                context.drawImage(image, 0, 0);
                return context.getImageData(0, 0, image.width, image.height).data;
              };
              const [p, q] = [pixels(x), pixels(y)];
              let count = 0;
              for (let i = 0; i < p.length; i += 4)
                if (p[i] !== q[i] || p[i + 1] !== q[i + 1] || p[i + 2] !== q[i + 2]) count++;
              return count;
            }
            """,
            new[] { Convert.ToBase64String(expected), Convert.ToBase64String(actual) });
}
