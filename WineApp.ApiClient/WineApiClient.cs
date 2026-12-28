using System.Globalization;
using System.Net;
using System.Net.Http.Json;
using WineApp.ApiClient.Requests;
using WineApp.Contracts.Wines;

namespace WineApp.ApiClient;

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
        SaveWineRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        using var form = new MultipartFormDataContent();

        // Add wine information
        void AddField(string name, string? value)
        {
            if (value is not null)
            {
                form.Add(new StringContent(value), name);
            }
        }

        AddField("WineName", request.WineName);
        AddField("WineDescription", request.WineDescription);
        AddField("WineProducer", request.WineProducer);
        AddField("WineCountry", request.WineCountry);
        AddField("WineRegion", request.WineRegion);
        AddField("WineType", request.WineType.ToString());
        AddField("CustomWineType", request.CustomWineType);
        AddField("WineGrape", request.WineGrape);

        AddField(
            "WineYear",
            request.WineYear.ToString(CultureInfo.InvariantCulture));

        AddField(
            "AlcoholPercentage",
            request.AlcoholPercentage.ToString(
                CultureInfo.InvariantCulture));

        AddField("RecommendedFood", request.RecommendedFood);
        AddField("IsFineWine", request.IsFineWine.ToString());

        // Add optional image
        if (request.ImageStream is not null)
        {
            if (string.IsNullOrWhiteSpace(request.ImageFileName))
            {
                throw new InvalidDataException(
                    "Image file name is missing.");
            }

            if (request.ImageStream.CanSeek &&
                (request.ImageStream.Length == 0 ||
                 request.ImageStream.Length > 10 * 1024 * 1024))
            {
                throw new InvalidDataException(
                    "Invalid image size.");
            }

            var imageContent = new StreamContent(request.ImageStream);

            form.Add(
                imageContent,
                "Image",
                request.ImageFileName);
        }

        // Update existing wine
        if (request.WineId.HasValue)
        {
            using var response = await httpClient.PutAsync(
                $"api/wines/{request.WineId.Value}",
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