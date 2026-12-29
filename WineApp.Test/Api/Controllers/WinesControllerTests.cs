using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using WineApp.Api.Controllers;
using WineApp.Api.DTOs;
using WineApp.Application.Wines;
using WineApp.Contracts.Wines;
using WineApp.Domain.Wines.Enums;
using WineApp.Domain.Wines.Models;
namespace WineApp.Test.Api.Controllers;

public class WinesControllerTests
{
    private readonly Mock<IWineService> _wineServiceMock;
    private readonly WinesController _controller;

    public WinesControllerTests()
    {
        _wineServiceMock = new Mock<IWineService>();

        _controller = new WinesController(
            _wineServiceMock.Object,
            NullLogger<WinesController>.Instance);
    }

    // GET ALL

    [Fact]
    public async Task GetAllWines_WithExistingWines_ReturnsOk()
    {
        // Arrange
        var wines = new List<Wine>
        {
            CreateTestWine(),
            CreateTestWine()
        };

        _wineServiceMock
            .Setup(x => x.GetAllWinesAsync())
            .ReturnsAsync(wines);

        // Act
        var result = await _controller.GetAllWines();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var response = Assert.IsType<List<WineResponse>>(okResult.Value);

        Assert.Equal(2, response.Count);
        Assert.Equal(wines[0].WineId, response[0].WineId);
    }

    [Fact]
    public async Task GetAllWines_WithNoWines_ReturnsEmptyList()
    {
        // Arrange
        _wineServiceMock
            .Setup(x => x.GetAllWinesAsync())
            .ReturnsAsync(new List<Wine>());

        // Act
        var result = await _controller.GetAllWines();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var response = Assert.IsType<List<WineResponse>>(okResult.Value);

        Assert.Empty(response);
    }

    // GET BY ID

    [Fact]
    public async Task GetWineById_ExistingWine_ReturnsOk()
    {
        // Arrange
        var wine = CreateTestWine();

        _wineServiceMock
            .Setup(x => x.GetWineByIdAsync(wine.WineId))
            .ReturnsAsync(wine);

        // Act
        var result = await _controller.GetWineById(wine.WineId);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var response = Assert.IsType<WineResponse>(okResult.Value);

        Assert.Equal(wine.WineId, response.WineId);
        Assert.Equal(wine.WineName.Value, response.WineName);
        Assert.Equal(wine.WineYear.Value, response.WineYear);
        Assert.Equal(wine.WineType.ToString(), response.WineType);
    }

    [Fact]
    public async Task GetWineById_NonExistingWine_ReturnsNotFound()
    {
        // Arrange
        var id = Guid.NewGuid();

        _wineServiceMock
            .Setup(x => x.GetWineByIdAsync(id))
            .ReturnsAsync((Wine?)null);

        // Act
        var result = await _controller.GetWineById(id);

        // Assert
        Assert.IsType<NotFoundObjectResult>(result.Result);
    }

    // POST

    [Fact]
    public async Task CreateWine_ValidRequest_ReturnsCreated()
    {
        // Arrange
        var request = CreateValidRequest();

        // Act
        var result = await _controller.CreateWine(request);

        // Assert
        var objectResult = Assert.IsType<ObjectResult>(result);

        Assert.Equal(StatusCodes.Status201Created, objectResult.StatusCode);

        _wineServiceMock.Verify(x => x.AddWineAsync(
            request.WineName,
            request.WineDescription,
            request.WineProducer,
            request.WineCountry,
            request.WineRegion,
            request.WineType!.Value,
            request.CustomWineType,
            request.WineGrape,
            request.WineYear!.Value,
            request.AlcoholPercentage!.Value,
            request.RecommendedFood,
            null,
            null,
            request.IsFineWine),
            Times.Once);
    }

    [Fact]
    public async Task CreateWine_EmptyImage_ReturnsBadRequest()
    {
        // Arrange
        var request = CreateValidRequest();

        request.Image = new FormFile(
            Stream.Null, 0, 0, "Image", "wine.jpg");

        // Act
        var result = await _controller.CreateWine(request);

        // Assert
        Assert.IsType<BadRequestObjectResult>(result);

        _wineServiceMock.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task CreateWine_ImageExceedsSizeLimit_ReturnsBadRequest()
    {
        // Arrange
        var request = CreateValidRequest();

        request.Image = new FormFile(
            Stream.Null, 0, 10 * 1024 * 1024 + 1, "Image", "wine.jpg");

        // Act
        var result = await _controller.CreateWine(request);

        // Assert
        Assert.IsType<BadRequestObjectResult>(result);

        _wineServiceMock.VerifyNoOtherCalls();
    }

    // PUT

    [Fact]
    public async Task UpdateWine_ExistingWine_ReturnsOk()
    {
        // Arrange
        var wine = CreateTestWine();
        var request = CreateValidRequest();

        request.WineName = "Updated Barolo";

        _wineServiceMock
            .Setup(x => x.GetWineByIdAsync(wine.WineId))
            .ReturnsAsync(wine);

        // Act
        var result = await _controller.UpdateWine(wine.WineId, request);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<WineResponse>(okResult.Value);

        Assert.Equal(request.WineName, response.WineName);
        Assert.Equal(wine.WineId, response.WineId);

        _wineServiceMock.Verify(x => x.UpdateWineAsync(
            wine, null, null), Times.Once);
    }

    [Fact]
    public async Task UpdateWine_NonExistingWine_ReturnsNotFound()
    {
        // Arrange
        var id = Guid.NewGuid();
        var request = CreateValidRequest();

        _wineServiceMock
            .Setup(x => x.GetWineByIdAsync(id))
            .ReturnsAsync((Wine?)null);

        // Act
        var result = await _controller.UpdateWine(id, request);

        // Assert
        Assert.IsType<NotFoundObjectResult>(result);

        _wineServiceMock.Verify(x => x.UpdateWineAsync(
            It.IsAny<Wine>(),
            It.IsAny<Stream?>(),
            It.IsAny<string?>()),
            Times.Never);
    }

    [Fact]
    public async Task UpdateWine_WithoutNewImage_PreservesExistingImage()
    {
        // Arrange
        var wine = CreateTestWine();
        var request = CreateValidRequest();
        var existingImage = $"{Guid.NewGuid():N}.jpg";

        wine.ImageReference = existingImage;

        _wineServiceMock
            .Setup(x => x.GetWineByIdAsync(wine.WineId))
            .ReturnsAsync(wine);

        // Act
        var result = await _controller.UpdateWine(wine.WineId, request);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<WineResponse>(okResult.Value);

        Assert.Equal(existingImage, response.ImageReference);

        _wineServiceMock.Verify(x => x.UpdateWineAsync(
            wine, null, null), Times.Once);
    }

    // DELETE

    [Fact]
    public async Task DeleteWine_ExistingWine_ReturnsNoContent()
    {
        // Arrange
        var wine = CreateTestWine();

        _wineServiceMock
            .Setup(x => x.GetWineByIdAsync(wine.WineId))
            .ReturnsAsync(wine);

        // Act
        var result = await _controller.DeleteWine(wine.WineId);

        // Assert
        Assert.IsType<NoContentResult>(result);

        _wineServiceMock.Verify(
            x => x.DeleteWineAsync(wine.WineId),
            Times.Once);
    }

    [Fact]
    public async Task DeleteWine_NonExistingWine_ReturnsNotFound()
    {
        // Arrange
        var id = Guid.NewGuid();

        _wineServiceMock
            .Setup(x => x.GetWineByIdAsync(id))
            .ReturnsAsync((Wine?)null);

        // Act
        var result = await _controller.DeleteWine(id);

        // Assert
        Assert.IsType<NotFoundObjectResult>(result);

        _wineServiceMock.Verify(
            x => x.DeleteWineAsync(It.IsAny<Guid>()),
            Times.Never);
    }

    [Fact]
    public async Task DeleteWine_EmptyGuid_ReturnsBadRequest()
    {
        // Act
        var result = await _controller.DeleteWine(Guid.Empty);

        // Assert
        Assert.IsType<BadRequestObjectResult>(result);

        _wineServiceMock.VerifyNoOtherCalls();
    }

    // DELETE WINE IMAGE

    [Fact]
    public async Task DeleteWineImage_ExistingWine_ReturnsNoContent()
    {
        // Arrange
        var wine = CreateTestWine();
        wine.ImageReference = $"{Guid.NewGuid():N}.jpg";

        _wineServiceMock
            .Setup(x => x.GetWineByIdAsync(wine.WineId))
            .ReturnsAsync(wine);

        // Act
        var result = await _controller.DeleteWineImage(wine.WineId);

        // Assert
        Assert.IsType<NoContentResult>(result);

        _wineServiceMock.Verify(
            x => x.RemoveWineImageAsync(wine.WineId),
            Times.Once);

        _wineServiceMock.Verify(
            x => x.DeleteWineAsync(It.IsAny<Guid>()),
            Times.Never);
    }

    [Fact]
    public async Task DeleteWineImage_NonExistingWine_ReturnsNotFound()
    {
        // Arrange
        var id = Guid.NewGuid();

        _wineServiceMock
            .Setup(x => x.GetWineByIdAsync(id))
            .ReturnsAsync((Wine?)null);

        // Act
        var result = await _controller.DeleteWineImage(id);

        // Assert
        Assert.IsType<NotFoundObjectResult>(result);

        _wineServiceMock.Verify(
            x => x.RemoveWineImageAsync(It.IsAny<Guid>()),
            Times.Never);
    }

    [Fact]
    public async Task DeleteWineImage_EmptyGuid_ReturnsBadRequest()
    {
        // Act
        var result = await _controller.DeleteWineImage(Guid.Empty);

        // Assert
        Assert.IsType<BadRequestObjectResult>(result);

        _wineServiceMock.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task DeleteWineImage_WineWithoutImage_ReturnsNoContent()
    {
        // Arrange
        var wine = CreateTestWine();
        wine.ImageReference = null;

        _wineServiceMock
            .Setup(x => x.GetWineByIdAsync(wine.WineId))
            .ReturnsAsync(wine);

        // Act
        var result = await _controller.DeleteWineImage(wine.WineId);

        // Assert
        Assert.IsType<NoContentResult>(result);

        _wineServiceMock.Verify(
            x => x.RemoveWineImageAsync(wine.WineId),
            Times.Once);

        _wineServiceMock.Verify(
            x => x.DeleteWineAsync(It.IsAny<Guid>()),
            Times.Never);
    }

    // TEST HELPERS

    private static Wine CreateTestWine()
    {
        return new Wine
        {
            WineId = Guid.NewGuid(),
            WineName = new("Barolo"),
            WineDescription = new("A full-bodied Italian red wine."),
            WineProducer = new("Marchesi di Barolo"),
            WineCountry = new("Italy"),
            WineRegion = "Piedmont",
            WineType = WineType.Red,
            WineGrape = new("Nebbiolo"),
            WineYear = new(2020),
            AlcoholPercentage = new(14.5m),
            RecommendedFood = "Beef",
            IsFineWine = true
        };
    }

    private static CreateWineRequest CreateValidRequest()
    {
        return new CreateWineRequest
        {
            WineName = "Barolo",
            WineDescription = "A full-bodied Italian red wine.",
            WineProducer = "Marchesi di Barolo",
            WineCountry = "Italy",
            WineRegion = "Piedmont",
            WineType = WineType.Red,
            WineGrape = "Nebbiolo",
            WineYear = 2020,
            AlcoholPercentage = 14.5m,
            RecommendedFood = "Beef",
            IsFineWine = true
        };
    }
}