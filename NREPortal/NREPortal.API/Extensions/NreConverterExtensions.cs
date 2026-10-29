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
}
