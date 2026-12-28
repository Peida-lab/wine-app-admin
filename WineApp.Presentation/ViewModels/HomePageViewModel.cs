using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using WineApp.ApiClient;
using WineApp.Domain.Wines.Enums;
using WineApp.Domain.Wines.Models;
using WineApp.Presentation.Mappers;

namespace WineApp.Presentation.ViewModels;

public partial class HomePageViewModel(
    IWineApiClient wineApiClient)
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
    public partial bool HasError { get; set; }

    [ObservableProperty]
    public partial bool HasLoadedData { get; set; }

    [ObservableProperty]
    public partial string? ErrorMessage { get; set; }

    public ObservableCollection<Wine> RecentWines { get; } = [];

    // Load dashboard data from the Web API
    [RelayCommand]
    public async Task LoadWinesAsync()
    {
        if (IsLoading)
            return;

        IsLoading = true;
        HasError = false;
        ErrorMessage = null;

        ClearDashboard();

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

            // Display the five most recently registered wines
            foreach (var wine in wines.TakeLast(5).Reverse())
            {
                RecentWines.Add(wine);
            }

            HasLoadedData = true;
        }
        catch (HttpRequestException exception)
        {
            Debug.WriteLine(exception);

            ShowError(
                "Det gick inte att hämta viner från servern.");
        }
        catch (OperationCanceledException exception)
        {
            Debug.WriteLine(exception);

            ShowError(
                "Servern tog för lång tid på sig att svara.");
        }
        catch (Exception exception)
        {
            Debug.WriteLine(exception);

            ShowError(
                "Det gick inte att hämta vinerna.");
        }
        finally
        {
            IsLoading = false;
        }
    }

    // Clear dashboard data
    private void ClearDashboard()
    {
        HasLoadedData = false;

        TotalWines = 0;
        RedWines = 0;
        WhiteWines = 0;
        FineWines = 0;

        RecentWines.Clear();
    }

    // Display error message
    private void ShowError(string message)
    {
        ClearDashboard();

        HasError = true;
        ErrorMessage = message;
    }

    // Delete a wine and refresh the dashboard
    public async Task DeleteWineAsync(Guid wineId)
    {
        if (IsLoading)
            return;

        ErrorMessage = null;

        try
        {
            await wineApiClient.DeleteWineAsync(wineId);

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