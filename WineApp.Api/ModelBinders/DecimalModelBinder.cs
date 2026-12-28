using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.Globalization;

namespace WineApp.Api.ModelBinders;

public sealed class DecimalModelBinder : IModelBinder
{
    public Task BindModelAsync(
        ModelBindingContext bindingContext)
    {
        ArgumentNullException.ThrowIfNull(bindingContext);

        var valueResult = bindingContext.ValueProvider
            .GetValue(bindingContext.ModelName);

        if (valueResult == ValueProviderResult.None)
        {
            return Task.CompletedTask;
        }

        bindingContext.ModelState.SetModelValue(
            bindingContext.ModelName,
            valueResult);

        string? value = valueResult.FirstValue;

        if (string.IsNullOrWhiteSpace(value))
        {
            bindingContext.ModelState.TryAddModelError(
                bindingContext.ModelName,
                "Ange ett decimalvärde.");

            return Task.CompletedTask;
        }

        // Support both Swedish and international decimal separators
        string normalizedValue = value.Trim().Replace(',', '.');

        bool isValid = decimal.TryParse(
            normalizedValue,
            NumberStyles.AllowDecimalPoint |
            NumberStyles.AllowLeadingSign,
            CultureInfo.InvariantCulture,
            out decimal result);

        if (isValid)
        {
            bindingContext.Result =
                ModelBindingResult.Success(result);
        }
        else
        {
            bindingContext.ModelState.TryAddModelError(
                bindingContext.ModelName,
                "Ange ett giltigt decimalvärde.");
        }

        return Task.CompletedTask;
    }
}