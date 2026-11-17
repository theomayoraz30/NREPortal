using NREPortal.API.Models.DTOs;

namespace NREPortal.API.Business.Interfaces;

// Contract for saving the private installations declared by their owners.
public interface IPrivateInstallationService
{
    Task<PrivateInstallationDTO> CreateAsync(CreatePrivateInstallationDTO declaration);
}
