using NREPortal.API.Business.Services;
using NREPortal.DAL.Entities;

namespace NREPortal.API.Tests;

// Queries behind the dashboard, run against the seeded in-memory database.
public class NreServiceTests : IDisposable
{
    private readonly TestDatabase _database = new();
    private readonly NreService _service;

    public NreServiceTests() => _service = new NreService(_database.Context);

    public void Dispose() => _database.Dispose();

    private void RemoveAllProduction()
    {
        _database.Context.NreProductions.RemoveRange(_database.Context.NreProductions);
        _database.Context.EnergyCategories.RemoveRange(_database.Context.EnergyCategories);
        _database.Context.SaveChanges();
    }

    [Fact]
    public async Task GetSourcesAsync_ReturnsTheFourSourcesInOrder()
    {
        var sources = await _service.GetSourcesAsync();

        Assert.Equal(new[] { "pv", "mini-hydraulique", "eolien", "biogaz" }, sources.Select(s => s.Slug));
    }

    [Fact]
    public async Task GetProductionComparisonAsync_SumsTheMonthsOfEachSource()
    {
        var comparison = await _service.GetProductionComparisonAsync();

        var pvTotal = _database.Context.NreProductions.Where(p => p.NreSourceId == 1).Sum(p => p.ProductionKwh);
        Assert.Equal(pvTotal, comparison.Single(c => c.Slug == "pv").ProductionKwh, 3);
    }

    [Fact]
    public async Task GetSourceHistoryAsync_ReturnsMonthsInChronologicalOrder()
    {
        var history = await _service.GetSourceHistoryAsync("eolien");

        Assert.NotNull(history);
        Assert.Equal(history.Production.Select(p => p.Month).Order(), history.Production.Select(p => p.Month));
    }

    [Fact]
    public async Task GetSourceHistoryAsync_UnknownSlug_ReturnsNull()
        => Assert.Null(await _service.GetSourceHistoryAsync("nuclear"));

    [Fact]
    public async Task GetInstallationsAsync_IncludesTheSourceOfEachInstallation()
    {
        var installations = await _service.GetInstallationsAsync();

        Assert.NotEmpty(installations);
        Assert.All(installations, i => Assert.NotEmpty(i.SourceSlug));
    }

    // Power is the average over the month, so February (672 h) and January (744 h) differ.
    [Theory]
    [InlineData(1, 744)]
    [InlineData(2, 672)]
    public async Task GetMonthlyTrendAsync_DividesEnergyByTheHoursOfTheMonth(int month, int hours)
    {
        RemoveAllProduction();
        var date = new DateOnly(2025, month, 1);
        _database.Context.NreProductions.AddRange(
            new NreProduction { NreSourceId = 1, Month = date, ProductionKwh = hours },
            new NreProduction { NreSourceId = 2, Month = date, ProductionKwh = hours });
        _database.Context.SaveChanges();

        var trend = Assert.Single(await _service.GetMonthlyTrendAsync());

        Assert.Equal(2 * hours, trend.ProductionKwh);
        Assert.Equal(2, trend.PowerKw, 6);
    }

    [Fact]
    public async Task GetProductionBreakdownAsync_SharesAddUpTo100Percent()
    {
        var breakdown = await _service.GetProductionBreakdownAsync();

        Assert.Equal(100, breakdown.Sum(s => s.SharePercent), 6);
    }

    // Edge case: without any production the shares would be a division by zero.
    [Fact]
    public async Task GetProductionBreakdownAsync_NoProduction_ReturnsEmptyList()
    {
        RemoveAllProduction();

        Assert.Empty(await _service.GetProductionBreakdownAsync());
    }
}
