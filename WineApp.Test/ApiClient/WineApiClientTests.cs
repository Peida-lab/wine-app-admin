using System.Net;
using System.Net.Http.Json;
using WineApp.ApiClient;
using WineApp.ApiClient.Requests;
using WineApp.Contracts.Wines;
using WineApp.Domain.Wines.Enums;

namespace WineApp.Test.ApiClient;

public class WineApiClientTests
{
    // GET ALL

    [Fact]
    public async Task GetAllWinesAsync_ReturnsWineList()
    {
        // Arrange
        var wines = new List<WineResponse>
        {
            CreateTestWine(),
            CreateTestWine()
        };

        using var httpClient = CreateHttpClient(request =>
        {
            Assert.Equal(HttpMethod.Get, request.Method);
            Assert.Equal("/api/wines", request.RequestUri!.AbsolutePath);

            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = JsonContent.Create(wines)
            };
        });

        var client = new WineApiClient(httpClient);

        // Act
        var result = await client.GetAllWinesAsync();

        // Assert
        Assert.Equal(2, result.Count);
        Assert.Equal(wines[0].WineId, result[0].WineId);
        Assert.Equal(wines[0].WineName, result[0].WineName);
    }

    [Fact]
    public async Task GetAllWinesAsync_EmptyDatabase_ReturnsEmptyList()
    {
        // Arrange
        using var httpClient = CreateHttpClient(request =>
            new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = JsonContent.Create(new List<WineResponse>())
            });

        var client = new WineApiClient(httpClient);

        // Act
        var result = await client.GetAllWinesAsync();

        // Assert
        Assert.Empty(result);
    }

    // GET BY ID

    [Fact]
    public async Task GetWineByIdAsync_ExistingWine_ReturnsWine()
    {
        // Arrange
        var wine = CreateTestWine();

        using var httpClient = CreateHttpClient(request =>
        {
            Assert.Equal(HttpMethod.Get, request.Method);

            Assert.Equal(
                $"/api/wines/{wine.WineId}",
                request.RequestUri!.AbsolutePath);

            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = JsonContent.Create(wine)
            };
        });

        var client = new WineApiClient(httpClient);

        // Act
        var result = await client.GetWineByIdAsync(wine.WineId);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(wine.WineId, result.WineId);
        Assert.Equal(wine.WineName, result.WineName);
        Assert.Equal(wine.WineYear, result.WineYear);
        Assert.Equal(wine.AlcoholPercentage, result.AlcoholPercentage);
        Assert.Equal(wine.IsFineWine, result.IsFineWine);
    }

    [Fact]
    public async Task GetWineByIdAsync_NonExistingWine_ReturnsNull()
    {
        // Arrange
        using var httpClient = CreateHttpClient(request =>
            new HttpResponseMessage(HttpStatusCode.NotFound));

        var client = new WineApiClient(httpClient);

        // Act
        var result = await client.GetWineByIdAsync(Guid.NewGuid());

        // Assert
        Assert.Null(result);
    }

    // POST

    [Fact]
    public async Task SaveWineAsync_NewWine_SendsPostRequest()
    {
        // Arrange
        bool requestSent = false;

        using var httpClient = CreateHttpClient(request =>
        {
            requestSent = true;

            Assert.Equal(HttpMethod.Post, request.Method);

            Assert.Equal(
                "/api/wines",
                request.RequestUri!.AbsolutePath);

            var form = Assert.IsType<MultipartFormDataContent>(
                request.Content);

            Assert.Contains(form, field =>
                field.Headers.ContentDisposition?.Name?.Trim('"')
                    == "WineName");

            Assert.DoesNotContain(form, field =>
                field.Headers.ContentDisposition?.Name?.Trim('"')
                    == "Image");

            return new HttpResponseMessage(HttpStatusCode.Created);
        });

        var client = new WineApiClient(httpClient);

        // Act
        var result = await SaveTestWineAsync(client);

        // Assert
        Assert.True(requestSent);
        Assert.Null(result);
    }

    [Fact]
    public async Task SaveWineAsync_WithImage_IncludesImageInRequest()
    {
        // Arrange
        bool requestSent = false;

        using var imageStream = new MemoryStream(
            new byte[] { 1, 2, 3, 4 });

        using var httpClient = CreateHttpClient(request =>
        {
            requestSent = true;

            Assert.Equal(HttpMethod.Post, request.Method);

            var form = Assert.IsType<MultipartFormDataContent>(
                request.Content);

            var image = Assert.Single(form, field =>
                field.Headers.ContentDisposition?.Name?.Trim('"')
                == "Image");

            Assert.Equal(
                "wine.jpg",
                image.Headers.ContentDisposition!
                    .FileName?.Trim('"'));

            return new HttpResponseMessage(HttpStatusCode.Created);
        });

        var client = new WineApiClient(httpClient);

        // Act
        var result = await SaveTestWineAsync(
            client,
            imageStream: imageStream,
            imageFileName: "wine.jpg");

        // Assert
        Assert.True(requestSent);
        Assert.Null(result);
    }

    [Fact]
    public async Task SaveWineAsync_EmptyImage_ThrowsInvalidDataException()
    {
        // Arrange
        using var imageStream = new MemoryStream();

        using var httpClient = CreateHttpClient(request =>
            throw new InvalidOperationException(
                "No HTTP request should be sent."));

        var client = new WineApiClient(httpClient);

        // Act & Assert
        await Assert.ThrowsAsync<InvalidDataException>(() =>
            SaveTestWineAsync(
                client,
                imageStream: imageStream,
                imageFileName: "wine.jpg"));
    }

    [Fact]
    public async Task SaveWineAsync_MissingImageName_ThrowsInvalidDataException()
    {
        // Arrange
        using var imageStream = new MemoryStream(
            new byte[] { 1, 2, 3 });

        using var httpClient = CreateHttpClient(request =>
            throw new InvalidOperationException(
                "No HTTP request should be sent."));

        var client = new WineApiClient(httpClient);

        // Act & Assert
        await Assert.ThrowsAsync<InvalidDataException>(() =>
            SaveTestWineAsync(
                client,
                imageStream: imageStream,
                imageFileName: null));
    }

    [Fact]
    public async Task SaveWineAsync_OversizedImage_ThrowsInvalidDataException()
    {
        // Arrange
        using var imageStream = new MemoryStream();

        imageStream.SetLength(10 * 1024 * 1024 + 1);

        using var httpClient = CreateHttpClient(request =>
            throw new InvalidOperationException(
                "No HTTP request should be sent."));

        var client = new WineApiClient(httpClient);

        // Act & Assert
        await Assert.ThrowsAsync<InvalidDataException>(() =>
            SaveTestWineAsync(
                client,
                imageStream: imageStream,
                imageFileName: "wine.jpg"));
    }

    // PUT

    [Fact]
    public async Task SaveWineAsync_ExistingWine_SendsPutRequest()
    {
        // Arrange
        var wine = CreateTestWine();

        using var httpClient = CreateHttpClient(request =>
        {
            Assert.Equal(HttpMethod.Put, request.Method);

            Assert.Equal(
                $"/api/wines/{wine.WineId}",
                request.RequestUri!.AbsolutePath);

            Assert.IsType<MultipartFormDataContent>(request.Content);

            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = JsonContent.Create(wine)
            };
        });

        var client = new WineApiClient(httpClient);

        // Act
        var result = await SaveTestWineAsync(
            client,
            wineId: wine.WineId);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(wine.WineId, result.WineId);
        Assert.Equal(wine.WineName, result.WineName);
        Assert.Equal(wine.ImageReference, result.ImageReference);
    }

    // DELETE WINE

    [Fact]
    public async Task DeleteWineAsync_SendsCorrectDeleteRequest()
    {
        // Arrange
        var id = Guid.NewGuid();
        bool requestSent = false;

        using var httpClient = CreateHttpClient(request =>
        {
            requestSent = true;

            Assert.Equal(HttpMethod.Delete, request.Method);

            Assert.Equal(
                $"/api/wines/{id}",
                request.RequestUri!.AbsolutePath);

            return new HttpResponseMessage(HttpStatusCode.NoContent);
        });

        var client = new WineApiClient(httpClient);

        // Act
        await client.DeleteWineAsync(id);

        // Assert
        Assert.True(requestSent);
    }

    // DELETE IMAGE

    [Fact]
    public async Task RemoveWineImageAsync_SendsCorrectDeleteRequest()
    {
        // Arrange
        var id = Guid.NewGuid();
        bool requestSent = false;

        using var httpClient = CreateHttpClient(request =>
        {
            requestSent = true;

            Assert.Equal(HttpMethod.Delete, request.Method);

            Assert.Equal(
                $"/api/wines/{id}/image",
                request.RequestUri!.AbsolutePath);

            return new HttpResponseMessage(HttpStatusCode.NoContent);
        });

        var client = new WineApiClient(httpClient);

        // Act
        await client.RemoveWineImageAsync(id);

        // Assert
        Assert.True(requestSent);
    }

    // ERROR HANDLING

    [Fact]
    public async Task GetAllWinesAsync_ServerError_ThrowsHttpRequestException()
    {
        // Arrange
        using var httpClient = CreateHttpClient(request =>
            new HttpResponseMessage(
                HttpStatusCode.InternalServerError));

        var client = new WineApiClient(httpClient);

        // Act
        var exception = await Assert.ThrowsAsync<HttpRequestException>(
            () => client.GetAllWinesAsync());

        // Assert
        Assert.Equal(
            HttpStatusCode.InternalServerError,
            exception.StatusCode);
    }

    [Fact]
    public async Task SaveWineAsync_BadRequest_ThrowsHttpRequestException()
    {
        // Arrange
        using var httpClient = CreateHttpClient(request =>
            new HttpResponseMessage(HttpStatusCode.BadRequest));

        var client = new WineApiClient(httpClient);

        // Act
        var exception = await Assert.ThrowsAsync<HttpRequestException>(
            () => SaveTestWineAsync(client));

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, exception.StatusCode);
    }

    [Fact]
    public async Task DeleteWineAsync_NotFound_ThrowsHttpRequestException()
    {
        // Arrange
        using var httpClient = CreateHttpClient(request =>
            new HttpResponseMessage(HttpStatusCode.NotFound));

        var client = new WineApiClient(httpClient);

        // Act
        var exception = await Assert.ThrowsAsync<HttpRequestException>(
            () => client.DeleteWineAsync(Guid.NewGuid()));

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, exception.StatusCode);
    }

    [Fact]
    public async Task GetAllWinesAsync_Timeout_ThrowsOperationCanceledException()
    {
        // Arrange
        using var httpClient = CreateHttpClient(request =>
            throw new TaskCanceledException(
                "Simulated request timeout."));

        var client = new WineApiClient(httpClient);

        // Act & Assert
        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => client.GetAllWinesAsync());
    }

    [Fact]
    public async Task GetAllWinesAsync_ConnectionFailure_ThrowsHttpRequestException()
    {
        // Arrange
        using var httpClient = CreateHttpClient(request =>
            throw new HttpRequestException(
                "Simulated connection failure."));

        var client = new WineApiClient(httpClient);

        // Act & Assert
        await Assert.ThrowsAsync<HttpRequestException>(
            () => client.GetAllWinesAsync());
    }

    // TEST HELPERS

    private static HttpClient CreateHttpClient(
        Func<HttpRequestMessage, HttpResponseMessage> handler)
    {
        return new HttpClient(new FakeHttpMessageHandler(handler))
        {
            BaseAddress = new Uri("https://localhost:7155/")
        };
    }

    private static WineResponse CreateTestWine()
    {
        return new WineResponse
        {
            WineId = Guid.NewGuid(),
            WineName = "Barolo",
            WineDescription = "A full-bodied Italian red wine.",
            WineProducer = "Marchesi di Barolo",
            WineCountry = "Italy",
            WineRegion = "Piedmont",
            WineType = "Red",
            WineGrape = "Nebbiolo",
            WineYear = 2020,
            AlcoholPercentage = 14.5m,
            RecommendedFood = "Beef",
            ImageReference = $"{Guid.NewGuid():N}.jpg",
            IsFineWine = true
        };
    }

    private static Task<WineResponse?> SaveTestWineAsync(
    WineApiClient client,
    Guid? wineId = null,
    Stream? imageStream = null,
    string? imageFileName = null)
    {
        var request = new SaveWineRequest
        {
            WineId = wineId,
            WineName = "Barolo",
            WineDescription = "A full-bodied Italian red wine.",
            WineProducer = "Marchesi di Barolo",
            WineCountry = "Italy",
            WineRegion = "Piedmont",
            WineType = WineType.Red,
            CustomWineType = null,
            WineGrape = "Nebbiolo",
            WineYear = 2020,
            AlcoholPercentage = 14.5m,
            RecommendedFood = "Beef",
            ImageStream = imageStream,
            ImageFileName = imageFileName,
            IsFineWine = true
        };

        return client.SaveWineAsync(request);
    }


    // Simulate HTTP responses without a running API

    private sealed class FakeHttpMessageHandler(
        Func<HttpRequestMessage, HttpResponseMessage> handler)
        : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            return Task.FromResult(handler(request));
        }
    }
}