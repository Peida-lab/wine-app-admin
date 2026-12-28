namespace WineApp.Domain.Wines.ValueObjects;

public record WinePercentage
{
    public const decimal MinPercentage = 3m;
    public const decimal MaxPercentage = 25m;

    public decimal Value { get; }

    public WinePercentage(decimal value)
    {
        if (value < MinPercentage || value > MaxPercentage)
        {
            throw new ArgumentException(
                $"Alcohol percentage must be between " +
                $"{MinPercentage} and {MaxPercentage}.",
                nameof(value));
        }

        Value = value;
    }
}