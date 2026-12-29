using Microsoft.Extensions.Configuration;
using Moq;
using WineApp.Api.Security;

namespace WineApp.Test.Api.Security;

public class ApiKeyValidatorTests
{
    private const string ValidApiKey = "test-api-key-123456";

    private readonly Mock<IConfiguration> _configurationMock;
    private readonly ApiKeyValidator _validator;

    public ApiKeyValidatorTests()
    {
        _configurationMock = new Mock<IConfiguration>();

        _configurationMock
            .Setup(configuration => configuration["ApiSecurity:WriteApiKey"])
            .Returns(ValidApiKey);

        _validator = new ApiKeyValidator(_configurationMock.Object);
    }

    [Fact]
    public void IsValid_CorrectApiKey_ReturnsTrue()
    {
        // Act
        var result = _validator.IsValid(ValidApiKey);

        // Assert
        Assert.True(result);
    }

    [Theory]
    [InlineData("wrong-api-key")]
    [InlineData("test-api-key-123457")]
    [InlineData("TEST-API-KEY-123456")]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void IsValid_InvalidApiKey_ReturnsFalse(
        string? providedApiKey)
    {
        // Act
        var result = _validator.IsValid(providedApiKey);

        // Assert
        Assert.False(result);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_MissingApiKey_ThrowsInvalidOperationException(
        string? configuredApiKey)
    {
        // Arrange
        _configurationMock
            .Setup(configuration => configuration["ApiSecurity:WriteApiKey"])
            .Returns(configuredApiKey);

        // Act & Assert
        Assert.Throws<InvalidOperationException>(
            () => new ApiKeyValidator(_configurationMock.Object));
    }
}