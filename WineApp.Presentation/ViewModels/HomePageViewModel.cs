using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using WineApp.Application.Wines;
using WineApp.Domain.Wines.Enums;
using WineApp.Domain.Wines.Models;
using WineApp.Presentation.Mappers;
using WineApp.Presentation.Services.Api;

namespace WineApp.Presentation.ViewModels;

public partial class HomePageViewModel(
    IWineApiClient wineApiClient,
    IWineService wineService)
    : ObservableObject
{
    [ObservableProperty]
    public partial int TotalWines { get; set; }

    [ObservableProperty]
    public partial int RedWines { get; set; }

    [ObservableProperty]
    public partial int WhiteWines { get; set; }

    [ObservableProperty]
    public partial int FineWines { get; set; }

    [ObservableProperty]
    public partial bool IsLoading { get; set; }

    [ObservableProperty]
    public partial string? ErrorMessage { get; set; }

    public ObservableCollection<Wine> RecentWines { get; } = [];

    public async Task LoadWinesAsync()
    {
        IsLoading = true;
        ErrorMessage = null;

        try
        {
            var response = await wineApiClient.GetAllWinesAsync();

            var wines = response
                .Select(wine => wine.ToDomain())
                .ToList();

            // Update dashboard statistics
            TotalWines = wines.Count;

            RedWines = wines.Count(wine =>
                wine.WineType == WineType.Red);

            WhiteWines = wines.Count(wine =>
                wine.WineType == WineType.White);

            FineWines = wines.Count(wine =>
                wine.IsFineWine);

            // Refresh the five most recently registered wines
            RecentWines.Clear();

            foreach (var wine in wines.TakeLast(5).Reverse())
            {
                RecentWines.Add(wine);
            }
        }
        catch (HttpRequestException exception)
        {
            Debug.WriteLine(exception);

            ErrorMessage =
                "Det gick inte att hämta viner från servern.";
        }
        catch (TaskCanceledException exception)
        {
            Debug.WriteLine(exception);

            ErrorMessage =
                "Servern tog för lång tid på sig att svara.";
        }
        catch (Exception exception)
        {
            Debug.WriteLine(exception);

            ErrorMessage =
                "Det gick inte att hämta vinerna.";
        }
        finally
        {
            IsLoading = false;
        }
    }

    // Delete a wine and refresh the dashboard
    public async Task DeleteWineAsync(Guid wineId)
    {
        ErrorMessage = null;

        try
        {
            await wineService.DeleteWineAsync(wineId);

            await LoadWinesAsync();
        }
        catch (Exception exception)
        {
            Debug.WriteLine(exception);

            ErrorMessage =
                "Det gick inte att ta bort vinet.";
        }
    }
}