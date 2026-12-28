using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using WineApp.Contracts.Wines;
using WineApp.Domain.Wines.Enums;

namespace WineApp.Presentation.Services.Api;

public interface IWineApiClient
{
    Task<List<WineResponse>> GetAllWinesAsync();

    Task<WineResponse?> GetWineByIdAsync(Guid id);

    Task<WineResponse?> SaveWineAsync(
        Guid? wineId,
        string wineName,
        string wineDescription,
        string wineProducer,
        string wineCountry,
        string? wineRegion,
        WineType wineType,
        string? customWineType,
        string wineGrape,
        int wineYear,
        decimal alcoholPercentage,
        string? recommendedFood,
        Stream? imageStream,
        string? imageFileName,
        bool isFineWine);

    Task DeleteWineAsync(Guid id);
    Task RemoveWineImageAsync(Guid id);
}