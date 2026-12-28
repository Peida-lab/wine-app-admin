using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using WineApp.Api.ModelBinders;
using WineApp.Domain.Wines.Enums;

namespace WineApp.Api.DTOs;

public sealed class CreateWineRequest
{
    [Required]
    public required string WineName { get; set; }

    [Required]
    public required string WineDescription { get; set; }

    [Required]
    public required string WineProducer { get; set; }

    [Required]
    public required string WineCountry { get; set; }

    public string? WineRegion { get; set; }

    [Required]
    [EnumDataType(typeof(WineType))]
    public WineType? WineType { get; set; }

    public string? CustomWineType { get; set; }

    [Required]
    public required string WineGrape { get; set; }

    [Required]
    public int? WineYear { get; set; }

    [Required]
    [ModelBinder(BinderType = typeof(DecimalModelBinder))]
    public decimal? AlcoholPercentage { get; set; }

    public string? RecommendedFood { get; set; }

    public bool IsFineWine { get; set; }

    public IFormFile? Image { get; set; }
}