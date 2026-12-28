using WineApp.Domain.Wines.ValueObjects;

namespace WineApp.Test.Domain.Wines.ValueObjects;

public class WinePercentageTests
{
    [Theory]
    [InlineData(3)]
    [InlineData(3.1)]
    [InlineData(5)]
    [InlineData(8)]
    [InlineData(13.5)]
    [InlineData(20)]
    [InlineData(24.9)]
    [InlineData(25)]
    public void Constructor_ValidPercentage_SetsValue(
        double input)
    {
        // Arrange
        decimal percentage = (decimal)input;

        // Act
        var result = new WinePercentage(percentage);

        // Assert
        Assert.Equal(percentage, result.Value);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(0)]
    [InlineData(2.9)]
    [InlineData(25.1)]
    [InlineData(30)]
    [InlineData(100)]
    public void Constructor_InvalidPercentage_ThrowsArgumentException(
        double input)
    {
        // Arrange
        decimal percentage = (decimal)input;

        // Act
        Action action = () => new WinePercentage(percentage);

        // Assert
        var exception = Assert.Throws<ArgumentException>(action);

        Assert.Equal("value", exception.ParamName);
    }
}