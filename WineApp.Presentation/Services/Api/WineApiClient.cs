using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using WineApp.Contracts.Wines;
using WineApp.Domain.Wines.Enums;

namespace WineApp.Presentation.Services.Api;

public sealed class WineApiClient(HttpClient httpClient)
    : IWineApiClient
{
    // Get all wines
    public async Task<List<WineResponse>> GetAllWinesAsync()
    {
        return await httpClient.GetFromJsonAsync<List<WineResponse>>(
            "api/wines")
            ?? throw new InvalidOperationException(
                "API returned an empty response.");
    }

    // Get wine by ID
    public async Task<WineResponse?> GetWineByIdAsync(Guid id)
    {
        using var response = await httpClient.GetAsync(
            $"api/wines/{id}");

        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<WineResponse>()
            ?? throw new InvalidOperationException(
                "API returned an empty response.");
    }

    // Create or update wine
    public async Task<WineResponse?> SaveWineAsync(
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
        bool isFineWine)
    {
        using var form = new MultipartFormDataContent();

        // Add wine information
        void AddField(string name, string? value)
        {
            if (value is not null)
            {
                form.Add(new StringContent(value), name);
            }
        }

        AddField("WineName", wineName);
        AddField("WineDescription", wineDescription);
        AddField("WineProducer", wineProducer);
        AddField("WineCountry", wineCountry);
        AddField("WineRegion", wineRegion);
        AddField("WineType", wineType.ToString());
        AddField("CustomWineType", customWineType);
        AddField("WineGrape", wineGrape);

        AddField(
            "WineYear",
            wineYear.ToString(CultureInfo.InvariantCulture));

        AddField(
            "AlcoholPercentage",
            alcoholPercentage.ToString(CultureInfo.CurrentCulture));

        AddField("RecommendedFood", recommendedFood);
        AddField("IsFineWine", isFineWine.ToString());

        // Add optional image
        if (imageStream is not null)
        {
            if (string.IsNullOrWhiteSpace(imageFileName))
            {
                throw new InvalidDataException(
                    "Image file name is missing.");
            }

            if (imageStream.CanSeek &&
                (imageStream.Length == 0 ||
                 imageStream.Length > 10 * 1024 * 1024))
            {
                throw new InvalidDataException(
                    "Invalid image size.");
            }

            var imageContent = new StreamContent(imageStream);

            form.Add(
                imageContent,
                "Image",
                imageFileName);
        }

        // Update existing wine
        if (wineId.HasValue)
        {
            using var response = await httpClient.PutAsync(
                $"api/wines/{wineId.Value}",
                form);

            response.EnsureSuccessStatusCode();

            return await response.Content
                .ReadFromJsonAsync<WineResponse>()
                ?? throw new InvalidOperationException(
                    "API returned an empty response.");
        }

        // Create new wine
        using var createResponse = await httpClient.PostAsync(
            "api/wines",
            form);

        createResponse.EnsureSuccessStatusCode();

        return null;
    }

    // Delete wine by ID
    public async Task DeleteWineAsync(Guid id)
    {
        using var response = await httpClient.DeleteAsync(
            $"api/wines/{id}");

        response.EnsureSuccessStatusCode();
    }

    // Remove image from an existing wine
    public async Task RemoveWineImageAsync(Guid id)
    {
        using var response = await httpClient.DeleteAsync(
            $"api/wines/{id}/image");

        response.EnsureSuccessStatusCode();
    }
}