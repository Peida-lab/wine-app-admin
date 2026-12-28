using WineApp.Domain.Wines.Enums;

namespace WineApp.ApiClient.Requests;

public sealed class SaveWineRequest
{
    public Guid? WineId { get; init; }

    public required string WineName { get; init; }

    public required string WineDescription { get; init; }

    public required string WineProducer { get; init; }

    public required string WineCountry { get; init; }

    public string? WineRegion { get; init; }

    public required WineType WineType { get; init; }

    public string? CustomWineType { get; init; }

    public required string WineGrape { get; init; }

    public required int WineYear { get; init; }

    public required decimal AlcoholPercentage { get; init; }

    public string? RecommendedFood { get; init; }

    public Stream? ImageStream { get; init; }

    public string? ImageFileName { get; init; }

    public bool IsFineWine { get; init; }
}