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

    public async Task<IReadOnlyList<NreSourceViewModel>?> GetSourcesAsync()
        => await GetAsync<List<NreSourceViewModel>>("ner/sources");

    public async Task<IReadOnlyList<NreSourceProductionViewModel>?> GetProductionComparisonAsync()
        => await GetAsync<List<NreSourceProductionViewModel>>("ner/comparison");

    public async Task<IReadOnlyList<NreInstallationViewModel>?> GetInstallationsAsync()
        => await GetAsync<List<NreInstallationViewModel>>("ner/installations");

    public Task<NreSourceHistoryViewModel?> GetSourceHistoryAsync(string slug)
        => GetAsync<NreSourceHistoryViewModel>($"ner/sources/{Uri.EscapeDataString(slug)}/production");

    public async Task<IReadOnlyList<NreMonthlyTrendViewModel>?> GetMonthlyTrendAsync()
        => await GetAsync<List<NreMonthlyTrendViewModel>>("ner/trend");

    public async Task<IReadOnlyList<ProductionShareViewModel>?> GetProductionBreakdownAsync()
        => await GetAsync<List<ProductionShareViewModel>>("ner/breakdown");

    private async Task<T?> GetAsync<T>(string path) where T : class
    {
        try
        {
            // GetFromJsonAsync uses web defaults, so camelCase JSON maps to our properties.
            return await _client.GetFromJsonAsync<T>($"{_baseUrl}/{path}");
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or System.Text.Json.JsonException)
        {
            // The pages show a message instead of failing when the API is down.
            _logger.LogWarning(ex, "Could not read {Path} from the API.", path);
            return null;
        }
    }
}
