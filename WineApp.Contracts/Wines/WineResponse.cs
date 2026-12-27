namespace WineApp.Contracts.Wines;

public sealed class WineResponse
{
    public Guid WineId { get; set; }
    public required string WineName { get; set; }
    public required string WineDescription { get; set; }
    public required string WineProducer { get; set; }
    public required string WineCountry { get; set; }
    public string? WineRegion { get; set; }
    public required string WineType { get; set; }
    public string? CustomWineType { get; set; }
    public required string WineGrape { get; set; }
    public int WineYear { get; set; }
    public decimal AlcoholPercentage { get; set; }
    public string? RecommendedFood { get; set; }
    public string? ImageReference { get; set; }
    public bool IsFineWine { get; set; }
}