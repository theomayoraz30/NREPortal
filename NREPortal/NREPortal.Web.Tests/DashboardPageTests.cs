using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Moq;
using NREPortal.Web.Models;
using NREPortal.Web.Services;
using HomePage = NREPortal.Web.Pages.IndexModel;
using NerPage = NREPortal.Web.Pages.Ner.IndexModel;
using SourcePage = NREPortal.Web.Pages.Ner.SourceModel;

namespace NREPortal.Web.Tests;

// Pages that read from the API. A loose mock returns null when not set up, which the pages treat as "API unavailable".
public class DashboardPageTests
{
    private readonly Mock<INreService> _api = new(MockBehavior.Strict);

    private static IReadOnlyList<NreSourceViewModel> Sources => new[] { new NreSourceViewModel { Slug = "pv" } };

    [Fact]
    public async Task Pages_ApiUnavailable_ShowAMessageInsteadOfFailing()
    {
        var down = new Mock<INreService>();
        var home = new HomePage(down.Object);
        var ner = new NerPage(down.Object);
        var source = new SourcePage(down.Object);

        await home.OnGetAsync();
        await ner.OnGetAsync();
        await source.OnGetAsync("pv");

        Assert.True(home.ApiUnavailable);
        Assert.True(ner.ApiUnavailable);
        Assert.True(source.ApiUnavailable);
    }

    [Fact]
    public async Task HomeAndNerPages_ExposeTheApiDataAsCamelCaseJson()
    {
        _api.Setup(a => a.GetMonthlyTrendAsync()).ReturnsAsync(new[] { new NreMonthlyTrendViewModel() });
        _api.Setup(a => a.GetProductionBreakdownAsync()).ReturnsAsync(new[] { new ProductionShareViewModel() });
        _api.Setup(a => a.GetSourcesAsync()).ReturnsAsync(Sources);
        _api.Setup(a => a.GetProductionComparisonAsync()).ReturnsAsync(new[] { new NreSourceProductionViewModel() });
        _api.Setup(a => a.GetInstallationsAsync()).ReturnsAsync(new[] { new NreInstallationViewModel() });
        var home = new HomePage(_api.Object);
        var ner = new NerPage(_api.Object);

        await home.OnGetAsync();
        await ner.OnGetAsync();

        Assert.Contains("powerKw", home.TrendJson);
        Assert.Contains("sharePercent", home.BreakdownJson);
        Assert.Contains("productionKwh", ner.ComparisonJson);
        Assert.Contains("latitude", ner.InstallationsJson);
    }

    [Fact]
    public async Task SourcePage_UnknownSlug_Returns404WithoutAskingForHistory()
    {
        _api.Setup(a => a.GetSourcesAsync()).ReturnsAsync(Sources);

        var result = await new SourcePage(_api.Object).OnGetAsync("nuclear");

        Assert.IsType<NotFoundResult>(result);
        _api.Verify(a => a.GetSourceHistoryAsync(It.IsAny<string>()), Times.Never);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task SourcePage_KnownSlug_ShowsHistoryOrAMessage(bool historyAvailable)
    {
        _api.Setup(a => a.GetSourcesAsync()).ReturnsAsync(Sources);
        _api.Setup(a => a.GetSourceHistoryAsync("pv"))
            .ReturnsAsync(historyAvailable ? new NreSourceHistoryViewModel { Slug = "pv" } : null);
        var page = new SourcePage(_api.Object);

        Assert.IsType<PageResult>(await page.OnGetAsync("pv"));

        Assert.Equal(!historyAvailable, page.ApiUnavailable);
    }
}
