using Backend.Controllers;
using Backend.Services;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;
using System.Threading.Tasks;
using System.Collections.Generic;

public class ExchangeRatesControllerTests
{
    private ExchangeRatesController GetController(
        Mock<ExchangeRateController> rateServiceMock,
        Mock<ForecastDiffService> forecastServiceMock)
    {
        return new ExchangeRatesController(
            rateServiceMock.Object,
            forecastServiceMock.Object
        );
    }

    [Fact]
    public async Task GetAll_ReturnsOk()
    {
        var rateService = new Mock<ExchangeRateController>(null);
        rateService.Setup(s => s.GetAllAsync())
                   .ReturnsAsync(new List<object>());

        var forecastService = new Mock<ForecastDiffService>(null);
        var controller = GetController(rateService, forecastService);

        var result = await controller.GetAll();

        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task Search_ReturnsBadRequest_WhenMissingParams()
    {
        var controller = GetController(
            new Mock<ExchangeRateController>(null),
            new Mock<ForecastDiffService>(null)
        );

        var result = await controller.Search(null, null);

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task Search_ReturnsBadRequest_WhenInvalidParams()
    {
        var controller = GetController(
            new Mock<ExchangeRateController>(null),
            new Mock<ForecastDiffService>(null)
        );

        var result = await controller.Search("abc", "12");

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task Search_ReturnsNotFound_WhenNoData()
    {
        var rateService = new Mock<ExchangeRateController>(null);
        rateService.Setup(s => s.SearchAsync(2024, 5))
                   .ReturnsAsync((object)null);

        var controller = GetController(rateService, new Mock<ForecastDiffService>(null));

        var result = await controller.Search("2024", "5");

        Assert.IsType<NotFoundObjectResult>(result);
    }

    [Fact]
    public async Task Search_ReturnsOk_WhenFound()
    {
        var rateService = new Mock<ExchangeRateController>(null);
        rateService.Setup(s => s.SearchAsync(2024, 5))
                   .ReturnsAsync(new { });

        var controller = GetController(rateService, new Mock<ForecastDiffService>(null));

        var result = await controller.Search("2024", "5");

        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task GetSorted_ReturnsOk()
    {
        var rateService = new Mock<ExchangeRateController>(null);
        rateService.Setup(s => s.GetSortedAsync("month", "asc"))
                   .ReturnsAsync(new List<object>());

        var controller = GetController(rateService, new Mock<ForecastDiffService>(null));

        var result = await controller.GetSorted();

        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task GetForecastDiffMatrix_ReturnsBadRequest_WhenNoData()
    {
        var forecastService = new Mock<ForecastDiffService>(null);
        forecastService.Setup(s => s.BuildAsync())
                       .ReturnsAsync((object)null);

        var controller = GetController(new Mock<ExchangeRateController>(null), forecastService);

        var result = await controller.GetForecastDiffMatrix();

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task GetForecastDiffMatrix_ReturnsOk_WhenDataExists()
    {
        var forecastService = new Mock<ForecastDiffService>(null);
        forecastService.Setup(s => s.BuildAsync())
                       .ReturnsAsync(new { });

        var controller = GetController(new Mock<ExchangeRateController>(null), forecastService);

        var result = await controller.GetForecastDiffMatrix();

        Assert.IsType<OkObjectResult>(result);
    }
}
