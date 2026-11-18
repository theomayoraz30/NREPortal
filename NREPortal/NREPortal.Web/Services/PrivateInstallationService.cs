using NREPortal.Web.Models;

namespace NREPortal.Web.Services;

// HTTP adapter for the private installation endpoint of NREPortal.API.
public class PrivateInstallationService : IPrivateInstallationService
{
    private readonly HttpClient _client;
    private readonly string _baseUrl;
    private readonly ILogger<PrivateInstallationService> _logger;

    public PrivateInstallationService(HttpClient client, IConfiguration configuration, ILogger<PrivateInstallationService> logger)
    {
        _client = client;
        _baseUrl = configuration["MySettings:WebApiBaseUrl"]!;
        _logger = logger;
    }

    public async Task<PrivateInstallationViewModel?> SubmitAsync(RegistrationDraft draft)
    {
        // The enums are sent by name (e.g. "Solar") so the API does not depend on their order.
        var declaration = new
        {
            draft.Location!.Street,
            draft.Location.Number,
            draft.Location.PostalCode,
            draft.Location.City,
            EnergyType = draft.InstallationType!.EnergyType?.ToString(),
            IntegrationType = draft.InstallationType.IntegrationType?.ToString(),
            PvCellType = draft.InstallationType.PvCellType?.ToString(),
            AzimuthDeg = draft.Orientation!.Azimuth,
            TiltDeg = draft.Orientation.Tilt,
            LengthM = draft.Surface!.Length,
            WidthM = draft.Surface.Width
        };

        try
        {
            var response = await _client.PostAsJsonAsync($"{_baseUrl}/installations", declaration);
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("The API refused the declaration with status {StatusCode}.", response.StatusCode);
                return null;
            }

            return await response.Content.ReadFromJsonAsync<PrivateInstallationViewModel>();
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or System.Text.Json.JsonException)
        {
            // The page shows a message instead of failing when the API is down.
            _logger.LogWarning(ex, "Could not send the declaration to the API.");
            return null;
        }
    }
}
