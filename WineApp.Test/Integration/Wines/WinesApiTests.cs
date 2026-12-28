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
}