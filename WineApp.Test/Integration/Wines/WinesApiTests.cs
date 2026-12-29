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

    // API KEY AUTHENTICATION

    [Fact]
    public async Task GetAllWines_WithoutApiKey_ReturnsOk()
    {
        // Arrange
        await using var factory = new WineAppFactory();

        using var client = CreateClient(factory, includeApiKey: false);

        // Act
        using var response = await client.GetAsync("/api/wines");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("invalid-api-key")]
    public async Task CreateWine_MissingOrInvalidApiKey_ReturnsUnauthorized(
        string? apiKey)
    {
        // Arrange
        await using var factory = new WineAppFactory();

        using var client = CreateClient(factory, includeApiKey: false);

        if (apiKey is not null)
        {
            client.DefaultRequestHeaders.Add("X-Api-Key", apiKey);
        }

        using var form = CreateWineForm();

        // Act
        using var response = await client.PostAsync(
            "/api/wines",
            form);

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("invalid-api-key")]
    public async Task UpdateWine_MissingOrInvalidApiKey_ReturnsUnauthorized(
        string? apiKey)
    {
        // Arrange
        await using var factory = new WineAppFactory();

        using var client = CreateClient(factory, includeApiKey: false);

        if (apiKey is not null)
        {
            client.DefaultRequestHeaders.Add("X-Api-Key", apiKey);
        }

        using var form = CreateWineForm();

        var id = Guid.NewGuid();

        // Act
        using var response = await client.PutAsync(
            $"/api/wines/{id}",
            form);

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("invalid-api-key")]
    public async Task DeleteWine_MissingOrInvalidApiKey_ReturnsUnauthorized(
        string? apiKey)
    {
        // Arrange
        await using var factory = new WineAppFactory();

        using var client = CreateClient(factory, includeApiKey: false);

        if (apiKey is not null)
        {
            client.DefaultRequestHeaders.Add("X-Api-Key", apiKey);
        }

        var id = Guid.NewGuid();

        // Act
        using var response = await client.DeleteAsync(
            $"/api/wines/{id}");

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("invalid-api-key")]
    public async Task DeleteWineImage_MissingOrInvalidApiKey_ReturnsUnauthorized(
        string? apiKey)
    {
        // Arrange
        await using var factory = new WineAppFactory();

        using var client = CreateClient(factory, includeApiKey: false);

        if (apiKey is not null)
        {
            client.DefaultRequestHeaders.Add("X-Api-Key", apiKey);
        }

        var id = Guid.NewGuid();

        // Act
        using var response = await client.DeleteAsync(
            $"/api/wines/{id}/image");

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    // GET ALL

    [Fact]
    public async Task GetAllWines_EmptyDatabase_ReturnsEmptyList()
    {
        // Arrange
        await using var factory = new WineAppFactory();

        using var client = CreateClient(factory);

        // Verify isolated storage configuration
        var storagePaths = factory.Services
            .GetRequiredService<WineStoragePaths>();

        Assert.Equal(
            factory.StoragePaths.DatabasePath,
            storagePaths.DatabasePath);

        Assert.True(File.Exists(storagePaths.DatabasePath));

        // Act
        using var response = await client.GetAsync("/api/wines");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var wines = await response.Content
            .ReadFromJsonAsync<List<WineResponse>>();

        Assert.NotNull(wines);
        Assert.Empty(wines);
    }

    // POST

    [Fact]
    public async Task CreateWine_ValidRequest_SavesWineInDatabase()
    {
        // Arrange
        await using var factory = new WineAppFactory();

        using var client = CreateClient(factory);
        using var form = CreateWineForm();

        // Act
        using var createResponse = await client.PostAsync(
            "/api/wines",
            form);

        // Assert
        Assert.Equal(
            HttpStatusCode.Created,
            createResponse.StatusCode);

        // Retrieve saved wines
        using var getResponse = await client.GetAsync("/api/wines");

        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

        var wines = await getResponse.Content
            .ReadFromJsonAsync<List<WineResponse>>();

        Assert.NotNull(wines);

        var wine = Assert.Single(wines);

        Assert.NotEqual(Guid.Empty, wine.WineId);
        Assert.Equal("Barolo", wine.WineName);
        Assert.Equal(
            "A full-bodied Italian red wine.",
            wine.WineDescription);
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

    // GET BY ID

    [Fact]
    public async Task GetWineById_NonExistingWine_ReturnsNotFound()
    {
        // Arrange
        await using var factory = new WineAppFactory();

        using var client = CreateClient(factory);

        var id = Guid.NewGuid();

        // Act
        using var response = await client.GetAsync(
            $"/api/wines/{id}");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task GetWineById_ExistingWine_ReturnsCorrectWine()
    {
        // Arrange
        await using var factory = new WineAppFactory();

        using var client = CreateClient(factory);
        using var form = CreateWineForm();

        using var createResponse = await client.PostAsync(
            "/api/wines",
            form);

        Assert.Equal(
            HttpStatusCode.Created,
            createResponse.StatusCode);

        var wines = await client.GetFromJsonAsync<List<WineResponse>>(
            "/api/wines");

        Assert.NotNull(wines);

        var createdWine = Assert.Single(wines);

        // Act
        using var response = await client.GetAsync(
            $"/api/wines/{createdWine.WineId}");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var wine = await response.Content
            .ReadFromJsonAsync<WineResponse>();

        Assert.NotNull(wine);
        Assert.Equal(createdWine.WineId, wine.WineId);
        Assert.Equal("Barolo", wine.WineName);
        Assert.Equal("Nebbiolo", wine.WineGrape);
        Assert.Equal(14.5m, wine.AlcoholPercentage);
        Assert.True(wine.IsFineWine);
    }

    // PUT

    [Fact]
    public async Task UpdateWine_ExistingWine_UpdatesWineInDatabase()
    {
        // Arrange
        await using var factory = new WineAppFactory();

        using var client = CreateClient(factory);
        using var form = CreateWineForm();

        using var createResponse = await client.PostAsync(
            "/api/wines",
            form);

        Assert.Equal(
            HttpStatusCode.Created,
            createResponse.StatusCode);

        var wines = await client.GetFromJsonAsync<List<WineResponse>>(
            "/api/wines");

        Assert.NotNull(wines);

        var createdWine = Assert.Single(wines);

        using var updateForm = CreateWineForm("Updated Barolo");

        // Act
        using var response = await client.PutAsync(
            $"/api/wines/{createdWine.WineId}",
            updateForm);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var updatedWine = await client.GetFromJsonAsync<WineResponse>(
            $"/api/wines/{createdWine.WineId}");

        Assert.NotNull(updatedWine);
        Assert.Equal(createdWine.WineId, updatedWine.WineId);
        Assert.Equal("Updated Barolo", updatedWine.WineName);
    }

    [Fact]
    public async Task UpdateWine_NonExistingWine_ReturnsNotFound()
    {
        // Arrange
        await using var factory = new WineAppFactory();

        using var client = CreateClient(factory);
        using var form = CreateWineForm();

        var id = Guid.NewGuid();

        // Act
        using var response = await client.PutAsync(
            $"/api/wines/{id}",
            form);

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    // DELETE

    [Fact]
    public async Task DeleteWine_ExistingWine_RemovesWineFromDatabase()
    {
        // Arrange
        await using var factory = new WineAppFactory();

        using var client = CreateClient(factory);
        using var form = CreateWineForm();

        using var createResponse = await client.PostAsync(
            "/api/wines",
            form);

        Assert.Equal(
            HttpStatusCode.Created,
            createResponse.StatusCode);

        var wines = await client.GetFromJsonAsync<List<WineResponse>>(
            "/api/wines");

        Assert.NotNull(wines);

        var createdWine = Assert.Single(wines);

        // Act
        using var response = await client.DeleteAsync(
            $"/api/wines/{createdWine.WineId}");

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        using var getResponse = await client.GetAsync(
            $"/api/wines/{createdWine.WineId}");

        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);

        var remainingWines = await client
            .GetFromJsonAsync<List<WineResponse>>("/api/wines");

        Assert.NotNull(remainingWines);
        Assert.Empty(remainingWines);
    }

    [Fact]
    public async Task DeleteWine_NonExistingWine_ReturnsNotFound()
    {
        // Arrange
        await using var factory = new WineAppFactory();

        using var client = CreateClient(factory);

        var id = Guid.NewGuid();

        // Act
        using var response = await client.DeleteAsync(
            $"/api/wines/{id}");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task DeleteWine_EmptyId_ReturnsBadRequest()
    {
        // Arrange
        await using var factory = new WineAppFactory();

        using var client = CreateClient(factory);

        // Act
        using var response = await client.DeleteAsync(
            $"/api/wines/{Guid.Empty}");

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    // VALIDATION

    [Theory]
    [InlineData("WineName")]
    [InlineData("WineDescription")]
    [InlineData("WineProducer")]
    [InlineData("WineCountry")]
    [InlineData("WineType")]
    [InlineData("WineGrape")]
    [InlineData("WineYear")]
    [InlineData("AlcoholPercentage")]
    public async Task CreateWine_MissingRequiredField_ReturnsBadRequest(
        string fieldName)
    {
        // Arrange
        await using var factory = new WineAppFactory();

        using var client = CreateClient(factory);
        using var form = CreateWineForm(omitField: fieldName);

        // Act
        using var response = await client.PostAsync(
            "/api/wines",
            form);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var wines = await client.GetFromJsonAsync<List<WineResponse>>(
            "/api/wines");

        Assert.NotNull(wines);
        Assert.Empty(wines);
    }

    [Theory]
    [InlineData("WineYear", "1799")]
    [InlineData("WineYear", "9999")]
    [InlineData("WineYear", "invalid")]
    [InlineData("WineType", "InvalidType")]
    [InlineData("AlcoholPercentage", "invalid")]
    [InlineData("AlcoholPercentage", "2.99")]
    [InlineData("AlcoholPercentage", "25.01")]
    [InlineData("AlcoholPercentage", "-1")]
    [InlineData("WineName", "   ")]
    public async Task CreateWine_InvalidFieldValue_ReturnsBadRequest(
    string fieldName,
    string fieldValue)
    {
        // Arrange
        await using var factory = new WineAppFactory();

        using var client = CreateClient(factory);

        using var form = CreateWineForm(
            omitField: fieldName);

        form.Add(new StringContent(fieldValue), fieldName);

        // Act
        using var response = await client.PostAsync(
            "/api/wines",
            form);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var wines = await client.GetFromJsonAsync<List<WineResponse>>(
            "/api/wines");

        Assert.NotNull(wines);
        Assert.Empty(wines);
    }

    [Theory]
    [InlineData("3", 3)]
    [InlineData("25", 25)]
    [InlineData("14,5", 14.5)]
    [InlineData("14.5", 14.5)]
    public async Task CreateWine_ValidAlcoholPercentage_SavesWine(
    string input,
    double expectedPercentage)
    {
        // Arrange
        await using var factory = new WineAppFactory();

        using var client = CreateClient(factory);

        using var form = CreateWineForm(
            omitField: "AlcoholPercentage");

        form.Add(
            new StringContent(input),
            "AlcoholPercentage");

        // Act
        using var response = await client.PostAsync(
            "/api/wines",
            form);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var wines = await client.GetFromJsonAsync<List<WineResponse>>(
            "/api/wines");

        Assert.NotNull(wines);

        var wine = Assert.Single(wines);

        Assert.Equal(
            (decimal)expectedPercentage,
            wine.AlcoholPercentage);
    }

    // IMAGE UPLOAD

    [Fact]
    public async Task CreateWine_WithValidImage_SavesWineAndImage()
    {


        // Arrange
        await using var factory = new WineAppFactory();

        using var client = CreateClient(factory);
        using var form = CreateWineForm();

        byte[] imageBytes = Convert.FromBase64String(
            "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR42mP8/x8AAwMCAO+jR1sAAAAASUVORK5CYII=");

        using var imageContent = new ByteArrayContent(imageBytes);

        imageContent.Headers.ContentType =
            new System.Net.Http.Headers.MediaTypeHeaderValue(
                "image/png");

        form.Add(imageContent, "Image", "wine.png");

        // Act
        using var response = await client.PostAsync(
            "/api/wines",
            form);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var wines = await client.GetFromJsonAsync<List<WineResponse>>(
            "/api/wines");

        Assert.NotNull(wines);

        var wine = Assert.Single(wines);

        Assert.False(string.IsNullOrWhiteSpace(wine.ImageReference));

        var imagePath = Path.Combine(
            factory.StoragePaths.ImagesFolder,
            wine.ImageReference!);

        Assert.True(File.Exists(imagePath));

        var savedBytes = await File.ReadAllBytesAsync(imagePath);

        Assert.Equal(imageBytes, savedBytes);
    }

    [Theory]
    [InlineData("wine.gif", "image/gif", 100)]
    [InlineData("wine.txt", "text/plain", 100)]
    [InlineData("wine.png", "image/png", 100)]
    [InlineData("wine.jpg", "image/jpeg", 100)]
    [InlineData("wine.png", "image/png", 0)]
    [InlineData("wine.png", "image/png", 10485761)]
    public async Task CreateWine_WithInvalidImage_ReturnsBadRequest(
    string fileName,
    string contentType,
    int fileSize)
    {
        // Arrange
        await using var factory = new WineAppFactory();

        using var client = CreateClient(factory);
        using var form = CreateWineForm();

        byte[] imageBytes = new byte[fileSize];

        using var imageContent = new ByteArrayContent(imageBytes);

        imageContent.Headers.ContentType =
            new System.Net.Http.Headers.MediaTypeHeaderValue(
                contentType);

        form.Add(imageContent, "Image", fileName);

        // Act
        using var response = await client.PostAsync(
            "/api/wines",
            form);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var wines = await client.GetFromJsonAsync<List<WineResponse>>(
            "/api/wines");

        Assert.NotNull(wines);
        Assert.Empty(wines);

        Assert.Empty(
            Directory.GetFiles(factory.StoragePaths.ImagesFolder));
    }


    // IMAGE UPDATE

    [Fact]
    public async Task UpdateWine_WithNewImage_ReplacesExistingImage()
    {
        // Arrange
        await using var factory = new WineAppFactory();

        using var client = CreateClient(factory);
        using var createForm = CreateWineForm();

        byte[] imageBytes = Convert.FromBase64String(
            "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR42mP8/x8AAwMCAO+jR1sAAAAASUVORK5CYII=");

        using var originalImage = new ByteArrayContent(imageBytes);

        originalImage.Headers.ContentType =
            new System.Net.Http.Headers.MediaTypeHeaderValue(
                "image/png");

        createForm.Add(originalImage, "Image", "original.png");

        using var createResponse = await client.PostAsync(
            "/api/wines",
            createForm);

        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);

        var wines = await client.GetFromJsonAsync<List<WineResponse>>(
            "/api/wines");

        Assert.NotNull(wines);

        var createdWine = Assert.Single(wines);

        Assert.False(string.IsNullOrWhiteSpace(
            createdWine.ImageReference));

        var oldImagePath = Path.Combine(
            factory.StoragePaths.ImagesFolder,
            createdWine.ImageReference!);

        Assert.True(File.Exists(oldImagePath));

        using var updateForm = CreateWineForm();

        using var newImage = new ByteArrayContent(imageBytes);

        newImage.Headers.ContentType =
            new System.Net.Http.Headers.MediaTypeHeaderValue(
                "image/png");

        updateForm.Add(newImage, "Image", "replacement.png");

        // Act
        using var response = await client.PutAsync(
            $"/api/wines/{createdWine.WineId}",
            updateForm);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var updatedWine = await client.GetFromJsonAsync<WineResponse>(
            $"/api/wines/{createdWine.WineId}");

        Assert.NotNull(updatedWine);

        Assert.Equal(createdWine.WineId, updatedWine.WineId);

        Assert.False(string.IsNullOrWhiteSpace(
            updatedWine.ImageReference));

        Assert.NotEqual(
            createdWine.ImageReference,
            updatedWine.ImageReference);

        var newImagePath = Path.Combine(
            factory.StoragePaths.ImagesFolder,
            updatedWine.ImageReference!);

        Assert.True(File.Exists(newImagePath));
        Assert.False(File.Exists(oldImagePath));

        Assert.Single(
            Directory.GetFiles(factory.StoragePaths.ImagesFolder));

        var savedBytes = await File.ReadAllBytesAsync(newImagePath);

        Assert.Equal(imageBytes, savedBytes);
    }


    [Fact]
    public async Task UpdateWine_WithoutNewImage_PreservesExistingImage()
    {
        // Arrange
        await using var factory = new WineAppFactory();

        using var client = CreateClient(factory);
        using var createForm = CreateWineForm();

        byte[] imageBytes = Convert.FromBase64String(
            "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR42mP8/x8AAwMCAO+jR1sAAAAASUVORK5CYII=");

        using var imageContent = new ByteArrayContent(imageBytes);

        imageContent.Headers.ContentType =
            new System.Net.Http.Headers.MediaTypeHeaderValue(
                "image/png");

        createForm.Add(imageContent, "Image", "wine.png");

        using var createResponse = await client.PostAsync(
            "/api/wines",
            createForm);

        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);

        var wines = await client.GetFromJsonAsync<List<WineResponse>>(
            "/api/wines");

        Assert.NotNull(wines);

        var createdWine = Assert.Single(wines);

        Assert.False(string.IsNullOrWhiteSpace(
            createdWine.ImageReference));

        var imagePath = Path.Combine(
            factory.StoragePaths.ImagesFolder,
            createdWine.ImageReference!);

        Assert.True(File.Exists(imagePath));

        using var updateForm = CreateWineForm(
            wineName: "Updated Barolo");

        // Act
        using var response = await client.PutAsync(
            $"/api/wines/{createdWine.WineId}",
            updateForm);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var updatedWine = await client.GetFromJsonAsync<WineResponse>(
            $"/api/wines/{createdWine.WineId}");

        Assert.NotNull(updatedWine);

        Assert.Equal(createdWine.WineId, updatedWine.WineId);
        Assert.Equal("Updated Barolo", updatedWine.WineName);

        Assert.Equal(
            createdWine.ImageReference,
            updatedWine.ImageReference);

        Assert.True(File.Exists(imagePath));

        Assert.Single(
            Directory.GetFiles(factory.StoragePaths.ImagesFolder));

        var savedBytes = await File.ReadAllBytesAsync(imagePath);

        Assert.Equal(imageBytes, savedBytes);
    }

    // IMAGE DELETE

    [Fact]
    public async Task DeleteWineImage_ExistingImage_RemovesImageAndPreservesWine()
    {
        // Arrange
        await using var factory = new WineAppFactory();

        using var client = CreateClient(factory);
        using var form = CreateWineForm();

        byte[] imageBytes = Convert.FromBase64String(
            "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR42mP8/x8AAwMCAO+jR1sAAAAASUVORK5CYII=");

        using var imageContent = new ByteArrayContent(imageBytes);

        imageContent.Headers.ContentType =
            new System.Net.Http.Headers.MediaTypeHeaderValue(
                "image/png");

        form.Add(imageContent, "Image", "wine.png");

        using var createResponse = await client.PostAsync(
            "/api/wines",
            form);

        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);

        var wines = await client.GetFromJsonAsync<List<WineResponse>>(
            "/api/wines");

        Assert.NotNull(wines);

        var createdWine = Assert.Single(wines);

        Assert.False(string.IsNullOrWhiteSpace(
            createdWine.ImageReference));

        var imagePath = Path.Combine(
            factory.StoragePaths.ImagesFolder,
            createdWine.ImageReference!);

        Assert.True(File.Exists(imagePath));

        // Act
        using var response = await client.DeleteAsync(
            $"/api/wines/{createdWine.WineId}/image");

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        var updatedWine = await client.GetFromJsonAsync<WineResponse>(
            $"/api/wines/{createdWine.WineId}");

        Assert.NotNull(updatedWine);

        Assert.Equal(createdWine.WineId, updatedWine.WineId);
        Assert.Equal(createdWine.WineName, updatedWine.WineName);
        Assert.Null(updatedWine.ImageReference);

        Assert.False(File.Exists(imagePath));

        Assert.Empty(
            Directory.GetFiles(factory.StoragePaths.ImagesFolder));
    }

    [Fact]
    public async Task DeleteWineImage_NonExistingWine_ReturnsNotFound()
    {
        // Arrange
        await using var factory = new WineAppFactory();

        using var client = CreateClient(factory);

        // Act
        using var response = await client.DeleteAsync(
            $"/api/wines/{Guid.NewGuid()}/image");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task DeleteWineImage_EmptyId_ReturnsBadRequest()
    {
        // Arrange
        await using var factory = new WineAppFactory();

        using var client = CreateClient(factory);

        // Act
        using var response = await client.DeleteAsync(
            $"/api/wines/{Guid.Empty}/image");

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
    // TEST HELPERS

    private static HttpClient CreateClient(
    WineAppFactory factory,
    bool includeApiKey = true)
    {
        var client = factory.CreateClient(
            new WebApplicationFactoryClientOptions
            {
                BaseAddress = new Uri("https://localhost")
            });

        if (includeApiKey)
        {
            client.DefaultRequestHeaders.Add(
                "X-Api-Key",
                WineAppFactory.TestApiKey);
        }

        return client;
    }

    private static MultipartFormDataContent CreateWineForm(
        string wineName = "Barolo",
        string? omitField = null)
    {
        var form = new MultipartFormDataContent();

        void AddField(string name, string value)
        {
            if (name != omitField)
            {
                form.Add(new StringContent(value), name);
            }
        }

        AddField("WineName", wineName);
        AddField("WineDescription", "A full-bodied Italian red wine.");
        AddField("WineProducer", "Marchesi di Barolo");
        AddField("WineCountry", "Italy");
        AddField("WineRegion", "Piedmont");
        AddField("WineType", "Red");
        AddField("WineGrape", "Nebbiolo");
        AddField("WineYear", "2020");
        AddField("AlcoholPercentage", "14.5");
        AddField("RecommendedFood", "Beef");
        AddField("IsFineWine", "true");

        return form;
    }
}