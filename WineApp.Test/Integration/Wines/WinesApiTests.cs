using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Net.Http.Json;
using WineApp.Contracts.Wines;
using WineApp.Infrastructure.Configuration;
using WineApp.Test.Integration.Infrastructure;

namespace WineApp.Test.Integration.Wines;

public class WinesApiTests
{
    [Fact]
    public async Task GetAllWines_EmptyDatabase_ReturnsEmptyList()
    {
        // Arrange
        await using var factory = new WineAppFactory();

        using var client = factory.CreateClient(
            new WebApplicationFactoryClientOptions
            {
                BaseAddress = new Uri("https://localhost")
            });

        // Verify isolated storage configuration
        var storagePaths = factory.Services
            .GetRequiredService<WineStoragePaths>();

        Assert.Equal(
            factory.StoragePaths.DatabasePath,
            storagePaths.DatabasePath);

        Assert.True(File.Exists(storagePaths.DatabasePath));

        // Act
        var response = await client.GetAsync("/api/wines");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var wines = await response.Content
            .ReadFromJsonAsync<List<WineResponse>>();

        Assert.NotNull(wines);
        Assert.Empty(wines);
    }

    [Fact]
    public async Task CreateWine_ValidRequest_SavesWineInDatabase()
    {
        // Arrange
        await using var factory = new WineAppFactory();

        using var client = factory.CreateClient(
            new WebApplicationFactoryClientOptions
            {
                BaseAddress = new Uri("https://localhost")
            });

        using var form = new MultipartFormDataContent();

        form.Add(new StringContent("Barolo"), "WineName");

        form.Add(
            new StringContent("A full-bodied Italian red wine."),
            "WineDescription");

        form.Add(new StringContent("Marchesi di Barolo"), "WineProducer");
        form.Add(new StringContent("Italy"), "WineCountry");
        form.Add(new StringContent("Piedmont"), "WineRegion");
        form.Add(new StringContent("Red"), "WineType");
        form.Add(new StringContent("Nebbiolo"), "WineGrape");
        form.Add(new StringContent("2020"), "WineYear");
        form.Add(new StringContent("14.5"), "AlcoholPercentage");
        form.Add(new StringContent("Beef"), "RecommendedFood");
        form.Add(new StringContent("true"), "IsFineWine");

        // Act - Create wine
        using var createResponse = await client.PostAsync(
            "/api/wines",
            form);

        // Assert - Creation succeeded
        Assert.Equal(
            HttpStatusCode.Created,
            createResponse.StatusCode);

        // Act - Retrieve saved wines
        using var getResponse = await client.GetAsync("/api/wines");

        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

        var wines = await getResponse.Content
            .ReadFromJsonAsync<List<WineResponse>>();

        // Assert - Verify saved wine information
        Assert.NotNull(wines);

        var wine = Assert.Single(wines);

        Assert.NotEqual(Guid.Empty, wine.WineId);
        Assert.Equal("Barolo", wine.WineName);
        Assert.Equal("A full-bodied Italian red wine.", wine.WineDescription);
        Assert.Equal("Marchesi di Barolo", wine.WineProducer);
        Assert.Equal("Italy", wine.WineCountry);
        Assert.Equal("Piedmont", wine.WineRegion);
        Assert.Equal("Red", wine.WineType);
        Assert.Equal("Nebbiolo", wine.WineGrape);
        Assert.Equal(2020, wine.WineYear);
        Assert.Equal(14.5m, wine.AlcoholPercentage);
        Assert.Equal("Beef", wine.RecommendedFood);
        Assert.True(wine.IsFineWine);
        Assert.Null(wine.ImageReference);
    }
}