using NREPortal.API.Models.DTOs;
using NREPortal.DAL.Entities;

namespace NREPortal.API.Extensions;

// Mapping between the private installation DTOs and the EF Core entity.
public static class PrivateInstallationConverterExtensions
{
    public static PrivateInstallation ToPrivateInstallation(this CreatePrivateInstallationDTO declaration, double surfaceM2, double? powerKw, double? yearlyProductionKwh) => new()
    {
        Street = declaration.Street,
        Number = declaration.Number,
        PostalCode = declaration.PostalCode,
        City = declaration.City,
        EnergyType = declaration.EnergyType,
        IntegrationType = declaration.IntegrationType,
        PvCellType = declaration.PvCellType,
        AzimuthDeg = declaration.AzimuthDeg,
        TiltDeg = declaration.TiltDeg,
        LengthM = declaration.LengthM,
        WidthM = declaration.WidthM,
        SurfaceM2 = surfaceM2,
        PowerKw = powerKw,
        YearlyProductionKwh = yearlyProductionKwh,
        DeclaredAt = DateTime.UtcNow
    };

    public static PrivateInstallationDTO ToPrivateInstallationDTO(this PrivateInstallation installation) => new()
    {
        Id = installation.PrivateInstallationId,
        RegistrationNumber = installation.RegistrationNumber ?? string.Empty,
        EnergyType = installation.EnergyType,
        SurfaceM2 = installation.SurfaceM2,
        PowerKw = installation.PowerKw,
        YearlyProductionKwh = installation.YearlyProductionKwh,
        DeclaredAt = installation.DeclaredAt
    };
}
