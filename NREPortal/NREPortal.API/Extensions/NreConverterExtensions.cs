using NREPortal.API.Models.DTOs;
using NREPortal.DAL.Entities;

namespace NREPortal.API.Extensions;

// Keeps NRE entity-to-DTO mapping in one place so EF Core entities
// are never sent directly over HTTP.
public static class NreConverterExtensions
{
    public static NreSourceDTO ToNreSourceDTO(this NreSource source) => new()
    {
        Slug = source.Slug,
        Name = source.Name,
        Label = source.Label
    };

    public static NreSourceProductionDTO ToNreSourceProductionDTO(this NreSource source, double productionKwh) => new()
    {
        Slug = source.Slug,
        Name = source.Name,
        ProductionKwh = productionKwh
    };

    public static NreMonthlyProductionDTO ToNreMonthlyProductionDTO(this NreProduction production) => new()
    {
        Month = production.Month,
        ProductionKwh = production.ProductionKwh
    };

    public static NreSourceHistoryDTO ToNreSourceHistoryDTO(this NreSource source) => new()
    {
        Slug = source.Slug,
        Name = source.Name,
        Production = source.Productions
            .OrderBy(p => p.Month)
            .Select(p => p.ToNreMonthlyProductionDTO())
            .ToList()
    };

    // The NreSource of the installation must be loaded.
    public static NreInstallationDTO ToNreInstallationDTO(this NreInstallation installation) => new()
    {
        Name = installation.Name,
        Latitude = installation.Latitude,
        Longitude = installation.Longitude,
        SourceSlug = installation.NreSource.Slug,
        SourceName = installation.NreSource.Name,
        Description = installation.Description,
        LastUpdate = installation.LastUpdate
    };

    // The database only stores energy, so the power is the average over the month:
    // kWh divided by the number of hours in that month.
    public static NreMonthlyTrendDTO ToNreMonthlyTrendDTO(this DateOnly month, double productionKwh) => new()
    {
        Month = month,
        ProductionKwh = productionKwh,
        PowerKw = productionKwh / (DateTime.DaysInMonth(month.Year, month.Month) * 24)
    };

    public static ProductionShareDTO ToProductionShareDTO(string name, double productionKwh, double totalKwh) => new()
    {
        Name = name,
        ProductionKwh = productionKwh,
        SharePercent = productionKwh / totalKwh * 100
    };
}
