using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using WineApp.Api.Controllers;
using WineApp.Infrastructure.Configuration;

namespace WineApp.Test.Api.Controllers;

public class ImagesControllerTests
{
    private readonly ImagesController _controller;

    public ImagesControllerTests()
    {
        var testFolder = Path.Combine(
            Path.GetTempPath(),
            "WineAppTests",
            Guid.NewGuid().ToString("N"));

        var storagePaths = new WineStoragePaths(testFolder);

        _controller = new ImagesController(
            storagePaths,
            NullLogger<ImagesController>.Instance);
    }

    [Theory]
    [InlineData("")]
    [InlineData("invalid.jpg")]
    [InlineData("wine.png")]
    [InlineData("1234567890123456789012345678901Z.jpg")]
    public void GetImage_InvalidFileName_ReturnsBadRequest(
        string fileName)
    {
        // Act
        var result = _controller.GetImage(fileName);

        // Assert
        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Theory]
    [InlineData(".gif")]
    [InlineData(".pdf")]
    [InlineData(".exe")]
    [InlineData(".webp")]
    public void GetImage_UnsupportedFormat_ReturnsBadRequest(
        string extension)
    {
        // Arrange
        var fileName = $"{Guid.NewGuid():N}{extension}";

        // Act
        var result = _controller.GetImage(fileName);

        // Assert
        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Theory]
    [InlineData(".jpg")]
    [InlineData(".jpeg")]
    [InlineData(".png")]
    public void GetImage_ImageDoesNotExist_ReturnsNotFound(
        string extension)
    {
        // Arrange
        var fileName = $"{Guid.NewGuid():N}{extension}";

        // Act
        var result = _controller.GetImage(fileName);

        // Assert
        Assert.IsType<NotFoundObjectResult>(result);
    }
}