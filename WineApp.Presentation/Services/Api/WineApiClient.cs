using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using WineApp.Contracts.Wines;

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

    // Delete wine by ID
    public async Task DeleteWineAsync(Guid id)
    {
        using var response = await httpClient.DeleteAsync(
            $"api/wines/{id}");

        response.EnsureSuccessStatusCode();
    }
}