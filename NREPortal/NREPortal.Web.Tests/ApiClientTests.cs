using System.Net;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Moq.Protected;
using NREPortal.Web.Models;
using NREPortal.Web.Services;

namespace NREPortal.Web.Tests;

// The HTTP handler is mocked, so the Web services are tested without any running API.
public class ApiClientTests
{
    private readonly Mock<HttpMessageHandler> _handler = new();
    private readonly IConfiguration _configuration = new ConfigurationBuilder()
        .AddInMemoryCollection(new Dictionary<string, string?> { ["MySettings:WebApiBaseUrl"] = "http://api.test/api" })
        .Build();
    private HttpRequestMessage? _request;
    private string? _sentBody;

    private void ApiAnswers(HttpStatusCode status, string body) =>
        _handler.Protected()
            .Setup<Task<HttpResponseMessage>>("SendAsync", ItExpr.IsAny<HttpRequestMessage>(), ItExpr.IsAny<CancellationToken>())
            .Returns(async (HttpRequestMessage request, CancellationToken _) =>
            {
                _request = request;
                _sentBody = request.Content is null ? null : await request.Content.ReadAsStringAsync();
                return new HttpResponseMessage(status) { Content = new StringContent(body) };
            });

    private void ApiIsDown() =>
        _handler.Protected()
            .Setup<Task<HttpResponseMessage>>("SendAsync", ItExpr.IsAny<HttpRequestMessage>(), ItExpr.IsAny<CancellationToken>())
            .ThrowsAsync(new HttpRequestException());

    private NreService NreClient() => new(new HttpClient(_handler.Object), _configuration, NullLogger<NreService>.Instance);

    private PrivateInstallationService InstallationClient() =>
        new(new HttpClient(_handler.Object), _configuration, NullLogger<PrivateInstallationService>.Instance);

    private static RegistrationDraft Draft() => new()
    {
        Location = new() { City = "Sion" },
        InstallationType = new() { EnergyType = EnergyType.Solar, PvCellType = PvCellType.Monocrystalline },
        Orientation = new() { Azimuth = 0, Tilt = 30 },
        Surface = new() { Length = 8, Width = 5 }
    };

    [Fact]
    public async Task GetSourceHistory_EscapesTheSlugInTheUrl()
    {
        ApiAnswers(HttpStatusCode.OK, """{"slug":"pv"}""");

        await NreClient().GetSourceHistoryAsync("a/b");

        Assert.Equal("http://api.test/api/ner/sources/a%2Fb/production", _request!.RequestUri!.AbsoluteUri);
    }

    [Fact]
    public async Task ReadEndpoints_DeserialiseTheApiAnswer()
    {
        ApiAnswers(HttpStatusCode.OK, "[{}]");
        var client = NreClient();

        Assert.Single((await client.GetSourcesAsync())!);
        Assert.Single((await client.GetProductionComparisonAsync())!);
        Assert.Single((await client.GetInstallationsAsync())!);
        Assert.Single((await client.GetMonthlyTrendAsync())!);
        Assert.Single((await client.GetProductionBreakdownAsync())!);
    }

    [Theory]
    [InlineData(HttpStatusCode.InternalServerError, "")]
    [InlineData(HttpStatusCode.OK, "<html>not json</html>")]
    public async Task Read_BrokenAnswer_ReturnsNull(HttpStatusCode status, string body)
    {
        ApiAnswers(status, body);

        Assert.Null(await NreClient().GetSourcesAsync());
    }

    // The API compares names ("Solar"), so sending enum numbers would silently skip the PV calculation.
    [Fact]
    public async Task Submit_SendsEnumsByName()
    {
        ApiAnswers(HttpStatusCode.Created, """{"registrationNumber":"1234567"}""");

        var saved = await InstallationClient().SubmitAsync(Draft());

        Assert.Equal("1234567", saved!.RegistrationNumber);
        Assert.Contains("\"energyType\":\"Solar\"", _sentBody);
        Assert.Contains("\"pvCellType\":\"Monocrystalline\"", _sentBody);
    }

    [Fact]
    public async Task Submit_DeclarationRefused_ReturnsNull()
    {
        ApiAnswers(HttpStatusCode.BadRequest, "");

        Assert.Null(await InstallationClient().SubmitAsync(Draft()));
    }

    [Fact]
    public async Task ApiDown_BothClientsReturnNull()
    {
        ApiIsDown();

        Assert.Null(await NreClient().GetSourcesAsync());
        Assert.Null(await InstallationClient().SubmitAsync(Draft()));
    }
}
