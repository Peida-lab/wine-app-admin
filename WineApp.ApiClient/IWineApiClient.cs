using WineApp.ApiClient.Requests;
using WineApp.Contracts.Wines;

namespace WineApp.ApiClient;

public interface IWineApiClient
{
    Task<List<WineResponse>> GetAllWinesAsync();

    Task<WineResponse?> GetWineByIdAsync(Guid id);

    Task<WineResponse?> SaveWineAsync(SaveWineRequest request);

    Task DeleteWineAsync(Guid id);

    Task RemoveWineImageAsync(Guid id);
}