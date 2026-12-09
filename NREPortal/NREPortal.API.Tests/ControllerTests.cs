using Microsoft.AspNetCore.Mvc;
using Moq;
using NREPortal.API.Business.Interfaces;
using NREPortal.API.Controllers;
using NREPortal.API.Models.DTOs;

namespace NREPortal.API.Tests;

// HTTP behaviour only: the business services are mocked, no database is involved.
public class ControllerTests
{
    private readonly Mock<INreService> _nre = new();

    [Fact]
    public async Task GetSourceProduction_UnknownSource_Returns404()
    {
        _nre.Setup(s => s.GetSourceHistoryAsync("nuclear")).ReturnsAsync((NreSourceHistoryDTO?)null);

        var result = await new NreController(_nre.Object).GetSourceProduction("nuclear");

        Assert.IsType<NotFoundObjectResult>(result);
    }

    [Fact]
    public async Task GetSourceProduction_KnownSource_ReturnsItsHistory()
    {
        var history = new NreSourceHistoryDTO { Slug = "pv" };
        _nre.Setup(s => s.GetSourceHistoryAsync("pv")).ReturnsAsync(history);

        var result = await new NreController(_nre.Object).GetSourceProduction("pv");

        Assert.Same(history, Assert.IsType<OkObjectResult>(result).Value);
    }

    [Fact]
    public async Task ListEndpoints_ReturnOkAndCallTheirServiceOnce()
    {
        var controller = new NreController(_nre.Object);

        Assert.IsType<OkObjectResult>(await controller.GetSources());
        Assert.IsType<OkObjectResult>(await controller.GetComparison());
        Assert.IsType<OkObjectResult>(await controller.GetInstallations());
        Assert.IsType<OkObjectResult>(await controller.GetMonthlyTrend());
        Assert.IsType<OkObjectResult>(await controller.GetProductionBreakdown());

        _nre.Verify(s => s.GetSourcesAsync(), Times.Once);
        _nre.Verify(s => s.GetProductionComparisonAsync(), Times.Once);
        _nre.Verify(s => s.GetInstallationsAsync(), Times.Once);
        _nre.Verify(s => s.GetMonthlyTrendAsync(), Times.Once);
        _nre.Verify(s => s.GetProductionBreakdownAsync(), Times.Once);
    }

    [Fact]
    public async Task CreateInstallation_Returns201WithTheSavedInstallation()
    {
        var saved = new PrivateInstallationDTO { RegistrationNumber = "1234567" };
        var service = new Mock<IPrivateInstallationService>();
        service.Setup(s => s.CreateAsync(It.IsAny<CreatePrivateInstallationDTO>())).ReturnsAsync(saved);

        var result = await new PrivateInstallationController(service.Object).Create(new CreatePrivateInstallationDTO());

        var response = Assert.IsType<ObjectResult>(result);
        Assert.Equal(201, response.StatusCode);
        Assert.Same(saved, response.Value);
    }
}
