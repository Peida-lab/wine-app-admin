
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Threading.Tasks;
using WineApp.Application.Wines;
using WineApp.Domain.Wines.Enums;
using WineApp.Domain.Wines.Models;
using WineApp.Domain.Wines.ValueObjects;

namespace WineApp.Presentation.ViewModels;

public partial class WineEditorViewModel(
    IWineService wineService)
    : ObservableObject
{
    private readonly IWineService _wineService = wineService;

    private Wine? _editingWine;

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
    public partial WineType SelectedWineType { get; set; } = WineType.Red;

    [ObservableProperty]
    public partial string CustomWineType { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string WineGrape { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string WineYear { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string AlcoholPercentage { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string RecommendedFood { get; set; } = string.Empty;

    [ObservableProperty]
    public partial bool IsFineWine { get; set; }

    [ObservableProperty]
    public partial string StatusMessage { get; set; } = string.Empty;

    [ObservableProperty]
    public partial bool IsEditMode { get; set; }

    [ObservableProperty]
    public partial bool IsRemovingImage { get; set; }

    // Original image stored in the application
    [ObservableProperty]
    public partial string? CurrentImageReference { get; set; }

    // Newly selected image, before saving
    [ObservableProperty]
    public partial string? SelectedImagePath { get; set; }

    [ObservableProperty]
    public partial string SelectedImageName { get; set; } =
        "Ingen bild vald";

    public string PageTitle =>
        IsEditMode ? "Redigera vin" : "Lägg till vin";

    public string SaveButtonText =>
        IsEditMode ? "Spara ändringar" : "Spara vin";

    // Enable removal only when a saved image exists
    public bool CanRemoveSavedImage =>
        IsEditMode &&
        _editingWine is not null &&
        !string.IsNullOrWhiteSpace(CurrentImageReference) &&
        !IsRemovingImage;

    public IReadOnlyList<WineType> WineTypes { get; } =
        Enum.GetValues<WineType>();

    partial void OnIsEditModeChanged(bool value)
    {
        OnPropertyChanged(nameof(PageTitle));
        OnPropertyChanged(nameof(SaveButtonText));
        OnPropertyChanged(nameof(CanRemoveSavedImage));
    }

    partial void OnCurrentImageReferenceChanged(string? value)
    {
        OnPropertyChanged(nameof(CanRemoveSavedImage));
    }

    partial void OnIsRemovingImageChanged(bool value)
    {
        OnPropertyChanged(nameof(CanRemoveSavedImage));
    }

    // Remember the newly selected image
    public void SetSelectedImage(string filePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);

        SelectedImagePath = filePath;
        SelectedImageName = Path.GetFileName(filePath);
    }

    // Load wine for adding or editing
    public async Task LoadWineAsync(Guid? wineId)
    {
        _editingWine = null;
        IsEditMode = wineId.HasValue;
        ResetForm();
        StatusMessage = string.Empty;

        if (!wineId.HasValue)
            return;

        try
        {
            Wine? wine =
                await _wineService.GetWineByIdAsync(wineId.Value);

            if (wine is null)
            {
                StatusMessage = "Vinet kunde inte hittas.";
                return;
            }

            _editingWine = wine;

            WineName = wine.WineName.Value;
            WineDescription = wine.WineDescription.Value;
            WineProducer = wine.WineProducer.Value;
            WineCountry = wine.WineCountry.Value;
            WineRegion = wine.WineRegion ?? string.Empty;
            SelectedWineType = wine.WineType;
            CustomWineType = wine.CustomWineType ?? string.Empty;
            WineGrape = wine.WineGrape.Value;
            WineYear = wine.WineYear.Value.ToString();

            AlcoholPercentage =
                wine.AlcoholPercentage.Value.ToString(
                    CultureInfo.GetCultureInfo("sv-SE"));

            RecommendedFood = wine.RecommendedFood ?? string.Empty;
            IsFineWine = wine.IsFineWine;

            // Display existing image
            CurrentImageReference = wine.ImageReference;

            SelectedImageName =
                string.IsNullOrWhiteSpace(wine.ImageReference)
                    ? "Ingen bild vald"
                    : "Bild sparad – välj en ny bild för att ersätta";
        }
        catch (Exception)
        {
            StatusMessage = "Det gick inte att hämta vinet.";
        }
    }

    // Remove the saved image without deleting the wine
    public async Task RemoveWineImageAsync()
    {
        if (!CanRemoveSavedImage || _editingWine is null)
            return;

        IsRemovingImage = true;
        StatusMessage = string.Empty;

        try
        {
            await _wineService.RemoveWineImageAsync(
                _editingWine.WineId);

            // Keep the editor model synchronized
            _editingWine.ImageReference = null;

            // Clear the existing and pending image previews
            CurrentImageReference = null;
            SelectedImagePath = null;
            SelectedImageName = "Ingen bild vald";

            StatusMessage =
                "Bilden har tagits bort. Övriga ändringar är inte sparade.";
        }
        catch (Exception)
        {
            StatusMessage = "Det gick inte att ta bort bilden.";
        }
        finally
        {
            IsRemovingImage = false;
        }
    }

    // Validate all wine inputs before saving
    private bool ValidateWineInputs(
        out int year,
        out decimal percentage)
    {
        List<string> errors = [];

        year = 0;
        percentage = 0;

        // Validate wine name
        if (string.IsNullOrWhiteSpace(WineName))
        {
            errors.Add("Du måste ange vinets namn.");
        }

        // Validate description
        if (string.IsNullOrWhiteSpace(WineDescription))
        {
            errors.Add("Du måste ange en beskrivning.");
        }
        else if (WineDescription.Trim().Length > 1000)
        {
            errors.Add(
                "Beskrivningen får vara högst 1 000 tecken.");
        }

        // Validate producer
        if (string.IsNullOrWhiteSpace(WineProducer))
        {
            errors.Add("Du måste ange en producent.");
        }

        // Validate country
        if (string.IsNullOrWhiteSpace(WineCountry))
        {
            errors.Add("Du måste ange ett land.");
        }

        // Custom wine type is required when Other is selected
        if (SelectedWineType == WineType.Other &&
            string.IsNullOrWhiteSpace(CustomWineType))
        {
            errors.Add("Du måste ange en annan vintyp.");
        }

        // Validate grape
        if (string.IsNullOrWhiteSpace(WineGrape))
        {
            errors.Add("Du måste ange en druva.");
        }

        // Validate vintage year
        if (string.IsNullOrWhiteSpace(WineYear))
        {
            errors.Add("Du måste ange en årgång.");
        }
        else if (!int.TryParse(WineYear, out year))
        {
            errors.Add("Årgången måste vara ett heltal.");
        }
        else if (year < 1800)
        {
            errors.Add(
                "Årgången får inte vara tidigare än 1800.");
        }
        else if (year > DateTime.Now.Year)
        {
            errors.Add(
                $"Årgången får inte vara senare än {DateTime.Now.Year}.");
        }

        // Validate alcohol percentage
        if (string.IsNullOrWhiteSpace(AlcoholPercentage))
        {
            errors.Add("Du måste ange alkoholhalten.");
        }
        else
        {
            bool validPercentage = decimal.TryParse(
                AlcoholPercentage,
                NumberStyles.AllowDecimalPoint,
                CultureInfo.GetCultureInfo("sv-SE"),
                out percentage);

            // Also accept a decimal point instead of comma
            if (!validPercentage)
            {
                validPercentage = decimal.TryParse(
                    AlcoholPercentage,
                    NumberStyles.AllowDecimalPoint,
                    CultureInfo.InvariantCulture,
                    out percentage);
            }

            if (!validPercentage)
            {
                errors.Add(
                    "Ange alkoholhalten som ett giltigt tal.");
            }
            else if (percentage < 8 || percentage > 20)
            {
                errors.Add(
                    "Alkoholhalten måste vara mellan 8 och 20 %.");
            }
        }

        // Display all validation errors
        if (errors.Count > 0)
        {
            StatusMessage =
                "Kontrollera följande uppgifter:\n• " +
                string.Join("\n• ", errors);

            return false;
        }

        return true;
    }

    // Save new wine or update existing wine
    [RelayCommand]
    private async Task SaveWineAsync()
    {
        if (IsRemovingImage)
            return;

        StatusMessage = string.Empty;

        if (IsEditMode && _editingWine is null)
        {
            StatusMessage =
                "Det finns inget vin att uppdatera.";
            return;
        }

        // Validate all inputs before saving
        if (!ValidateWineInputs(
            out int year,
            out decimal percentage))
        {
            return;
        }

        try
        {
            if (IsEditMode)
            {
                // Validate domain values before updating
                WineName validatedName = new(WineName);

                WineDescription validatedDescription =
                    new(WineDescription);

                WineProducer validatedProducer =
                    new(WineProducer);

                WineCountry validatedCountry =
                    new(WineCountry);

                WineGrape validatedGrape =
                    new(WineGrape);

                WineYear validatedYear =
                    new(year);

                WinePercentage validatedPercentage =
                    new(percentage);

                Wine wine = _editingWine!;

                wine.WineName = validatedName;
                wine.WineDescription = validatedDescription;
                wine.WineProducer = validatedProducer;
                wine.WineCountry = validatedCountry;
                wine.WineRegion = WineRegion;
                wine.WineType = SelectedWineType;
                wine.CustomWineType = CustomWineType;
                wine.WineGrape = validatedGrape;
                wine.WineYear = validatedYear;
                wine.AlcoholPercentage = validatedPercentage;
                wine.RecommendedFood = RecommendedFood;
                wine.IsFineWine = IsFineWine;

                // Open selected image, if any
                using FileStream? imageStream =
                    SelectedImagePath is null
                        ? null
                        : File.OpenRead(SelectedImagePath);

                await _wineService.UpdateWineAsync(
                    wine,
                    imageStream: imageStream,
                    imageFileName: SelectedImagePath is null
                        ? null
                        : Path.GetFileName(SelectedImagePath));

                // Switch preview to the saved image
                CurrentImageReference = wine.ImageReference;
                SelectedImagePath = null;

                SelectedImageName =
                    string.IsNullOrWhiteSpace(wine.ImageReference)
                        ? "Ingen bild vald"
                        : "Bild sparad – välj en ny bild för att ersätta";

                StatusMessage = "Ändringarna har sparats!";
            }
            else
            {
                // Open selected image, if any
                using FileStream? imageStream =
                    SelectedImagePath is null
                        ? null
                        : File.OpenRead(SelectedImagePath);

                await _wineService.AddWineAsync(
                    wineName: WineName,
                    wineDescription: WineDescription,
                    wineProducer: WineProducer,
                    wineCountry: WineCountry,
                    wineRegion: WineRegion,
                    wineType: SelectedWineType,
                    customWineType: CustomWineType,
                    wineGrape: WineGrape,
                    wineYear: year,
                    alcoholPercentage: percentage,
                    recommendedFood: RecommendedFood,
                    imageStream: imageStream,
                    imageFileName: SelectedImagePath is null
                        ? null
                        : Path.GetFileName(SelectedImagePath),
                    isFineWine: IsFineWine);

                ResetForm();
                StatusMessage = "Vinet har sparats!";
            }
        }
        catch (InvalidDataException)
        {
            StatusMessage =
                "Bilden måste vara en giltig JPG- eller PNG-fil och högst 10 MB.";
        }
        catch (ArgumentException)
        {
            StatusMessage =
                "Kontrollera vinets uppgifter och bildformat.";
        }
        catch (IOException)
        {
            StatusMessage =
                "Det gick inte att läsa eller spara bildfilen.";
        }
        catch (Exception)
        {
            StatusMessage =
                "Det gick inte att spara vinet.";
        }
    }

    // Clear form fields
    private void ResetForm()
    {
        WineName = string.Empty;
        WineDescription = string.Empty;
        WineProducer = string.Empty;
        WineCountry = string.Empty;
        WineRegion = string.Empty;
        SelectedWineType = WineType.Red;
        CustomWineType = string.Empty;
        WineGrape = string.Empty;
        WineYear = string.Empty;
        AlcoholPercentage = string.Empty;
        RecommendedFood = string.Empty;
        IsFineWine = false;

        CurrentImageReference = null;
        SelectedImagePath = null;
        SelectedImageName = "Ingen bild vald";
    }
}
