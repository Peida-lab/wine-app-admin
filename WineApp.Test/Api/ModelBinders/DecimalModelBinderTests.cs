using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.Primitives;
using System.Globalization;
using WineApp.Api.ModelBinders;

namespace WineApp.Test.Api.ModelBinders;

public class DecimalModelBinderTests
{
    private readonly DecimalModelBinder _binder = new();

    [Theory]
    [InlineData("13,5", "13.5")]
    [InlineData("13.5", "13.5")]
    [InlineData("5,75", "5.75")]
    [InlineData("5.75", "5.75")]
    [InlineData("3", "3")]
    [InlineData("25", "25")]
    [InlineData(" 14,5 ", "14.5")]
    public async Task BindModelAsync_ValidInput_ReturnsDecimal(
        string input,
        string expected)
    {
        // Arrange
        var context = CreateBindingContext(input);

        decimal expectedValue = decimal.Parse(
            expected,
            CultureInfo.InvariantCulture);

        // Act
        await _binder.BindModelAsync(context);

        // Assert
        Assert.True(context.Result.IsModelSet);
        Assert.Equal(expectedValue, context.Result.Model);
        Assert.Equal(0, context.ModelState.ErrorCount);
    }

    [Theory]
    [InlineData("abc")]
    [InlineData("13,5.5")]
    [InlineData("12..5")]
    [InlineData("14%")]
    [InlineData("")]
    [InlineData("   ")]
    public async Task BindModelAsync_InvalidInput_ReturnsModelError(
        string input)
    {
        // Arrange
        var context = CreateBindingContext(input);

        // Act
        await _binder.BindModelAsync(context);

        // Assert
        Assert.False(context.Result.IsModelSet);
        Assert.False(context.ModelState.IsValid);
        Assert.True(
            context.ModelState.ContainsKey("AlcoholPercentage"));
    }

    // TEST HELPERS

    private static DefaultModelBindingContext CreateBindingContext(
        string input)
    {
        var form = new FormCollection(
            new Dictionary<string, StringValues>
            {
                ["AlcoholPercentage"] = input
            });

        var valueProvider = new FormValueProvider(
            BindingSource.Form,
            form,
            CultureInfo.InvariantCulture);

        return new DefaultModelBindingContext
        {
            ModelName = "AlcoholPercentage",
            ModelState = new ModelStateDictionary(),
            ValueProvider = valueProvider
        };
    }
}