using NREPortal.Web.Models;

namespace NREPortal.Web.Services;

// HTTP adapter for the NRE endpoints of NREPortal.API.
public class NreService : INreService
{
    private readonly HttpClient _client;
    private readonly string _baseUrl;
    private readonly ILogger<NreService> _logger;

    public NreService(HttpClient client, IConfiguration configuration, ILogger<NreService> logger)
    {
        _client = client;
        _baseUrl = configuration["MySettings:WebApiBaseUrl"]!;
        _logger = logger;
    }

    public Task<IReadOnlyList<NreSourceViewModel>?> GetSourcesAsync()
        => GetListAsync<NreSourceViewModel>("ner/sources");

    public Task<IReadOnlyList<NreSourceProductionViewModel>?> GetProductionComparisonAsync()
        => GetListAsync<NreSourceProductionViewModel>("ner/comparison");

    public Task<IReadOnlyList<NreInstallationViewModel>?> GetInstallationsAsync()
        => GetListAsync<NreInstallationViewModel>("ner/installations");

    private async Task<IReadOnlyList<T>?> GetListAsync<T>(string path)
    {
        try
        {
            // GetFromJsonAsync uses web defaults, so camelCase JSON maps to our properties.
            return await _client.GetFromJsonAsync<List<T>>($"{_baseUrl}/{path}");
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or System.Text.Json.JsonException)
        {
            // The pages show a message instead of failing when the API is down.
            _logger.LogWarning(ex, "Could not read {Path} from the API.", path);
            return null;
        }
    }
}
