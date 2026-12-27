using Microsoft.AspNetCore.Mvc;
using WineApp.Api.Controllers;

namespace WineApp.Test.Api.Controllers;

public class ImagesControllerTests
{
    private readonly ImagesController _controller = new();

    [Theory]
    [InlineData("")]
    [InlineData("invalid.jpg")]
    [InlineData("wine.png")]
    [InlineData("1234567890123456789012345678901Z.jpg")]
    public void GetImage_InvalidFileName_ReturnsBadRequest(string fileName)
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
    public void GetImage_UnsupportedFormat_ReturnsBadRequest(string extension)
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
    public void GetImage_ImageDoesNotExist_ReturnsNotFound(string extension)
    {
        // Arrange
        var fileName = $"{Guid.NewGuid():N}{extension}";

        // Act
        var result = _controller.GetImage(fileName);

        // Assert
        Assert.IsType<NotFoundObjectResult>(result);
    }
}