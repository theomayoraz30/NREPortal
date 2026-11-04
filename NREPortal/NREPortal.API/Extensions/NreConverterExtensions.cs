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

    // The database only stores energy, so the power is the average over the month:
    // kWh divided by the number of hours in that month.
    public static NreMonthlyTrendDTO ToNreMonthlyTrendDTO(this DateOnly month, double productionKwh) => new()
    {
        Month = month,
        ProductionKwh = productionKwh,
        PowerKw = productionKwh / (DateTime.DaysInMonth(month.Year, month.Month) * 24)
    };
}
