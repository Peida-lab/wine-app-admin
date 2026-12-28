using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Diagnostics;
using System.Globalization;
using System.Net.Http;
using System.Threading.Tasks;
using WineApp.ApiClient;
using WineApp.Domain.Wines.Enums;
using WineApp.Presentation.Mappers;

namespace WineApp.Presentation.ViewModels;

public partial class WineDetailsViewModel(
    IWineApiClient wineApiClient)
    : ObservableObject
{
    private Guid? _wineId;

    [ObservableProperty]
    public partial string WineName { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string WineDescription { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string WineProducer { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string WineCountry { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string WineRegion { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string WineTypeText { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string WineGrape { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string WineYear { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string AlcoholPercentage { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string RecommendedFood { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string FineWineText { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string WineIdText { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string? ImageReference { get; set; }

    [ObservableProperty]
    public partial bool IsLoading { get; set; }

    [ObservableProperty]
    public partial bool IsWineLoaded { get; set; }

    [ObservableProperty]
    public partial bool HasError { get; set; }

    [ObservableProperty]
    public partial bool CanRetry { get; set; }

    [ObservableProperty]
    public partial string ErrorMessage { get; set; } = string.Empty;

    // Load wine details from the Web API
    public async Task LoadWineAsync(Guid? wineId)
    {
        if (IsLoading)
            return;

        _wineId = wineId;

        IsWineLoaded = false;
        HasError = false;
        CanRetry = false;
        ErrorMessage = string.Empty;
        ImageReference = null;

        if (!wineId.HasValue || wineId.Value == Guid.Empty)
        {
            ShowError("Inget vin har valts.", false);
            return;
        }

        IsLoading = true;

        try
        {

            var response = await wineApiClient
                .GetWineByIdAsync(wineId.Value);

            if (response is null)
            {
                ShowError("Vinet kunde inte hittas.", false);
                return;
            }

            var wine = response.ToDomain();

            WineName = wine.WineName.Value;
            WineDescription = wine.WineDescription.Value;
            WineProducer = wine.WineProducer.Value;
            WineCountry = wine.WineCountry.Value;

            WineRegion = string.IsNullOrWhiteSpace(wine.WineRegion)
                ? "Ej angiven"
                : wine.WineRegion;

            WineTypeText = wine.WineType switch
            {
                WineType.Red => "Rött vin",
                WineType.White => "Vitt vin",
                WineType.Rose => "Rosévin",
                WineType.Sparkling => "Mousserande",
                WineType.Dessert => "Dessertvin",

                WineType.Other =>
                    string.IsNullOrWhiteSpace(wine.CustomWineType)
                        ? "Övrigt"
                        : wine.CustomWineType,

                _ => "Okänd vintyp"
            };

            WineGrape = wine.WineGrape.Value;

            WineYear = wine.WineYear.Value.ToString();

            AlcoholPercentage =
                wine.AlcoholPercentage.Value.ToString(
                    "0.##",
                    CultureInfo.GetCultureInfo("sv-SE")) + " %";

            RecommendedFood =
                string.IsNullOrWhiteSpace(wine.RecommendedFood)
                    ? "Ej angiven"
                    : wine.RecommendedFood;

            FineWineText = wine.IsFineWine
                ? "Fine Wine – säljs endast på flaska"
                : "Husvin";

            WineIdText = wine.WineId.ToString();

            ImageReference = wine.ImageReference;

            IsWineLoaded = true;
        }
        catch (HttpRequestException exception)
        {
            Debug.WriteLine(exception);

            ShowError(
                "Det gick inte att hämta vinets information från servern.",
                true);
        }
        catch (OperationCanceledException exception)
        {
            Debug.WriteLine(exception);

            ShowError(
                "Servern tog för lång tid på sig att svara.",
                true);
        }
        catch (Exception exception)
        {
            Debug.WriteLine(exception);

            ShowError(
                "Det gick inte att hämta vinets information.",
                true);
        }
        finally
        {
            IsLoading = false;
        }
    }

    // Retry loading the selected wine
    [RelayCommand]
    private async Task RetryAsync()
    {
        if (IsLoading || !CanRetry)
            return;

        await LoadWineAsync(_wineId);
    }

    // Display error message
    private void ShowError(string message, bool canRetry)
    {
        IsWineLoaded = false;
        HasError = true;
        CanRetry = canRetry;
        ErrorMessage = message;
    }
}