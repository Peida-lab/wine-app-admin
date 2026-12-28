using System;
using WineApp.Contracts.Wines;
using WineApp.Domain.Wines.Enums;
using WineApp.Domain.Wines.Models;

namespace WineApp.Presentation.Mappers;

public static class WineMapper
{
    public static Wine ToDomain(this WineResponse response)
    {
        return new Wine
        {
            WineId = response.WineId,
            WineName = new(response.WineName),
            WineDescription = new(response.WineDescription),
            WineProducer = new(response.WineProducer),
            WineCountry = new(response.WineCountry),
            WineRegion = response.WineRegion,
            WineType = Enum.Parse<WineType>(
                response.WineType, ignoreCase: true),
            CustomWineType = response.CustomWineType,
            WineGrape = new(response.WineGrape),
            WineYear = new(response.WineYear),
            AlcoholPercentage = new(response.AlcoholPercentage),
            RecommendedFood = response.RecommendedFood,
            ImageReference = response.ImageReference,
            IsFineWine = response.IsFineWine
        };
    }
}