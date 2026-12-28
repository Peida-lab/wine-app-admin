using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using WineApp.Contracts.Wines;

namespace WineApp.Presentation.Services.Api;

public interface IWineApiClient
{
    Task<List<WineResponse>> GetAllWinesAsync();

    Task<WineResponse?> GetWineByIdAsync(Guid id);

    Task DeleteWineAsync(Guid id);
}