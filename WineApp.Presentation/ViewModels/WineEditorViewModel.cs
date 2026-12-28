using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using WineApp.ApiClient;
using WineApp.ApiClient.Requests;
using WineApp.Domain.Wines.Enums;
using WineApp.Domain.Wines.Models;
using WineApp.Domain.Wines.ValueObjects;
using WineApp.Presentation.Mappers;

namespace WineApp.Presentation.ViewModels;

public partial class WineEditorViewModel(
    IWineApiClient wineApiClient)
    : ObservableObject
{
    private readonly IWineApiClient _wineApiClient = wineApiClient;

    private Wine? _editingWine;

    private bool _validationEnabled;
    private CancellationTokenSource? _statusCancellation;

    // Wine information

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
    [NotifyPropertyChangedFor(nameof(IsCustomWineTypeVisible))]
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

    // Validation errors

    [ObservableProperty]
    public partial string? WineNameError { get; set; }

    [ObservableProperty]
    public partial string? WineDescriptionError { get; set; }

    [ObservableProperty]
    public partial string? WineProducerError { get; set; }

    [ObservableProperty]
    public partial string? WineCountryError { get; set; }

    [ObservableProperty]
    public partial string? CustomWineTypeError { get; set; }

    [ObservableProperty]
    public partial string? WineGrapeError { get; set; }

    [ObservableProperty]
    public partial string? WineYearError { get; set; }

    [ObservableProperty]
    public partial string? AlcoholPercentageError { get; set; }

    // Status messages

    [ObservableProperty]
    public partial string SuccessMessage { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string ErrorMessage { get; set; } = string.Empty;

    // Editor state

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsEditorEnabled))]
    [NotifyPropertyChangedFor(nameof(CanRemoveSavedImage))]
    public partial bool IsBusy { get; set; }

    [ObservableProperty]
    public partial string LoadingMessage { get; set; } = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsEditorEnabled))]
    [NotifyPropertyChangedFor(nameof(CanRemoveSavedImage))]
    public partial bool HasLoadError { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(PageTitle))]
    [NotifyPropertyChangedFor(nameof(SaveButtonText))]
    [NotifyPropertyChangedFor(nameof(CanRemoveSavedImage))]
    public partial bool IsEditMode { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CanRemoveSavedImage))]
    [NotifyPropertyChangedFor(nameof(IsEditorEnabled))]
    public partial bool IsRemovingImage { get; set; }

    // Image information

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CanRemoveSavedImage))]
    public partial string? CurrentImageReference { get; set; }

    [ObservableProperty]
    public partial string? SelectedImagePath { get; set; }

    [ObservableProperty]
    public partial string SelectedImageName { get; set; } =
        "Ingen bild vald";

    // Computed properties

    public bool IsEditorEnabled =>
        !IsBusy &&
        !IsRemovingImage &&
        !HasLoadError;

    public string PageTitle =>
        IsEditMode ? "Redigera vin" : "Lägg till vin";

    public string SaveButtonText =>
        IsEditMode ? "Spara ändringar" : "Spara vin";

    public bool IsCustomWineTypeVisible =>
        SelectedWineType == WineType.Other;

    public bool CanRemoveSavedImage =>
        IsEditorEnabled &&
        IsEditMode &&
        _editingWine is not null &&
        !string.IsNullOrWhiteSpace(CurrentImageReference);

    public IReadOnlyList<WineType> WineTypes { get; } =
        Enum.GetValues<WineType>();

    // Loading state management

    private void StartLoading(string message)
    {
        LoadingMessage = message;
        IsBusy = true;
    }

    private void StopLoading()
    {
        IsBusy = false;
        LoadingMessage = string.Empty;
    }

    // Status message handling

    private void ClearStatusMessages()
    {
        _statusCancellation?.Cancel();
        _statusCancellation?.Dispose();
        _statusCancellation = null;

        SuccessMessage = string.Empty;
        ErrorMessage = string.Empty;
    }

    private void ShowSuccessMessage(string message)
    {
        ClearStatusMessages();

        SuccessMessage = message;

        _statusCancellation = new CancellationTokenSource();

        _ = HideSuccessMessageAsync(_statusCancellation.Token);
    }

    public void ShowErrorMessage(string message)
    {
        ClearStatusMessages();

        ErrorMessage = message;
    }

    private void ShowLoadError(string message)
    {
        _editingWine = null;
        HasLoadError = true;

        ShowErrorMessage(message);
    }

    private async Task HideSuccessMessageAsync(
        CancellationToken cancellationToken)
    {
        try
        {
            await Task.Delay(3000, cancellationToken);

            cancellationToken.ThrowIfCancellationRequested();

            SuccessMessage = string.Empty;
        }
        catch (OperationCanceledException)
        {
            // A newer message replaced the previous one.
        }
    }

    // Live validation

    partial void OnWineNameChanged(string value)
    {
        if (_validationEnabled)
            ValidateWineName();
    }

    partial void OnWineDescriptionChanged(string value)
    {
        if (_validationEnabled)
            ValidateWineDescription();
    }

    partial void OnWineProducerChanged(string value)
    {
        if (_validationEnabled)
            ValidateWineProducer();
    }

    partial void OnWineCountryChanged(string value)
    {
        if (_validationEnabled)
            ValidateWineCountry();
    }

    partial void OnWineGrapeChanged(string value)
    {
        if (_validationEnabled)
            ValidateWineGrape();
    }

    partial void OnWineYearChanged(string value)
    {
        if (_validationEnabled)
            ValidateWineYear(out _);
    }

    partial void OnAlcoholPercentageChanged(string value)
    {
        if (_validationEnabled)
            ValidateAlcoholPercentage(out _);
    }

    partial void OnCustomWineTypeChanged(string value)
    {
        if (_validationEnabled)
            ValidateCustomWineType();
    }

    partial void OnSelectedWineTypeChanged(WineType value)
    {
        if (value != WineType.Other)
        {
            CustomWineTypeError = null;
        }
        else if (_validationEnabled)
        {
            ValidateCustomWineType();
        }
    }

    // Individual field validation

    private void ValidateWineName()
    {
        WineNameError = string.IsNullOrWhiteSpace(WineName)
            ? "Ange vinets namn."
            : null;
    }

    private void ValidateWineDescription()
    {
        if (string.IsNullOrWhiteSpace(WineDescription))
        {
            WineDescriptionError = "Ange en beskrivning.";
        }
        else if (WineDescription.Trim().Length > 1000)
        {
            WineDescriptionError =
                "Beskrivningen får vara högst 1 000 tecken.";
        }
        else
        {
            WineDescriptionError = null;
        }
    }

    private void ValidateWineProducer()
    {
        WineProducerError = string.IsNullOrWhiteSpace(WineProducer)
            ? "Ange en producent."
            : null;
    }

    private void ValidateWineCountry()
    {
        WineCountryError = string.IsNullOrWhiteSpace(WineCountry)
            ? "Ange ett land."
            : null;
    }

    private void ValidateCustomWineType()
    {
        CustomWineTypeError =
            IsCustomWineTypeVisible &&
            string.IsNullOrWhiteSpace(CustomWineType)
                ? "Ange en annan vintyp."
                : null;
    }

    private void ValidateWineGrape()
    {
        WineGrapeError = string.IsNullOrWhiteSpace(WineGrape)
            ? "Ange en druva."
            : null;
    }

    private void ValidateWineYear(out int year)
    {
        year = 0;

        if (string.IsNullOrWhiteSpace(WineYear))
        {
            WineYearError = "Ange en årgång.";
        }
        else if (!int.TryParse(WineYear, out year))
        {
            WineYearError = "Årgången måste vara ett heltal.";
        }
        else if (year < 1800)
        {
            WineYearError =
                "Årgången får inte vara tidigare än 1800.";
        }
        else if (year > DateTime.Now.Year)
        {
            WineYearError =
                $"Årgången får inte vara senare än {DateTime.Now.Year}.";
        }
        else
        {
            WineYearError = null;
        }
    }

    private void ValidateAlcoholPercentage(out decimal percentage)
    {
        percentage = 0;

        if (string.IsNullOrWhiteSpace(AlcoholPercentage))
        {
            AlcoholPercentageError = "Ange alkoholhalten.";
            return;
        }

        string input = AlcoholPercentage.Trim().Replace(',', '.');

        bool isValid = decimal.TryParse(
            input,
            NumberStyles.AllowDecimalPoint,
            CultureInfo.InvariantCulture,
            out percentage);

        if (!isValid)
        {
            AlcoholPercentageError = "Ange ett giltigt tal.";
        }
        else if (percentage < WinePercentage.MinPercentage ||
                 percentage > WinePercentage.MaxPercentage)
        {
            AlcoholPercentageError =
                $"Alkoholhalten måste vara mellan " +
                $"{WinePercentage.MinPercentage} och " +
                $"{WinePercentage.MaxPercentage} %.";
        }
        else
        {
            AlcoholPercentageError = null;
        }
    }

    // Validate the entire form

    private bool ValidateWineInputs(
        out int year,
        out decimal percentage)
    {
        _validationEnabled = true;

        ValidateWineName();
        ValidateWineDescription();
        ValidateWineProducer();
        ValidateWineCountry();
        ValidateCustomWineType();
        ValidateWineGrape();
        ValidateWineYear(out year);
        ValidateAlcoholPercentage(out percentage);

        return WineNameError is null &&
               WineDescriptionError is null &&
               WineProducerError is null &&
               WineCountryError is null &&
               CustomWineTypeError is null &&
               WineGrapeError is null &&
               WineYearError is null &&
               AlcoholPercentageError is null;
    }

    private void ClearValidationErrors()
    {
        _validationEnabled = false;

        WineNameError = null;
        WineDescriptionError = null;
        WineProducerError = null;
        WineCountryError = null;
        CustomWineTypeError = null;
        WineGrapeError = null;
        WineYearError = null;
        AlcoholPercentageError = null;
    }

    // Select image

    public void SetSelectedImage(string filePath)
    {
        if (!IsEditorEnabled)
            return;

        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);

        ClearStatusMessages();

        SelectedImagePath = filePath;
        SelectedImageName = Path.GetFileName(filePath);
    }

    // Load wine and manage editor state

    public async Task LoadWineAsync(Guid? wineId)
    {
        if (IsBusy)
            return;

        HasLoadError = false;

        StartLoading("Hämtar vin...");

        try
        {
            await LoadWineCoreAsync(wineId);
        }
        finally
        {
            StopLoading();
        }
    }

    // Load wine from the Web API

    private async Task LoadWineCoreAsync(Guid? wineId)
    {
        _editingWine = null;

        IsEditMode = wineId.HasValue;

        ResetForm();
        ClearStatusMessages();

        if (!wineId.HasValue)
            return;

        if (wineId.Value == Guid.Empty)
        {
            ShowLoadError("Ogiltigt vin-ID.");
            return;
        }

        try
        {

            var response = await _wineApiClient
                .GetWineByIdAsync(wineId.Value);

            Wine? wine = response?.ToDomain();

            if (wine is null)
            {
                ShowLoadError("Vinet kunde inte hittas.");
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

            CurrentImageReference = wine.ImageReference;

            SelectedImageName =
                string.IsNullOrWhiteSpace(wine.ImageReference)
                    ? "Ingen bild vald"
                    : "Bild sparad – välj en ny bild för att ersätta";

            OnPropertyChanged(nameof(CanRemoveSavedImage));
        }
        catch (HttpRequestException)
        {
            ShowLoadError(
                "Det gick inte att hämta vinet från servern.");
        }
        catch (OperationCanceledException)
        {
            ShowLoadError(
                "Servern tog för lång tid på sig att svara.");
        }
        catch (Exception)
        {
            ShowLoadError(
                "Det gick inte att hämta vinet.");
        }
    }

    // Remove saved image through the Web API

    public async Task RemoveWineImageAsync()
    {
        if (!CanRemoveSavedImage ||
            _editingWine is null ||
            SaveWineCommand.IsRunning)
        {
            return;
        }

        IsRemovingImage = true;

        ClearStatusMessages();
        StartLoading("Tar bort bild...");

        try
        {
            await _wineApiClient.RemoveWineImageAsync(
                _editingWine.WineId);

            _editingWine.ImageReference = null;

            CurrentImageReference = null;
            SelectedImagePath = null;
            SelectedImageName = "Ingen bild vald";

            ShowSuccessMessage(
                "Bilden har tagits bort. Övriga ändringar är inte sparade.");
        }
        catch (HttpRequestException exception)
        {
            ShowErrorMessage(exception.StatusCode switch
            {
                HttpStatusCode.NotFound =>
                    "Vinet kunde inte hittas.",

                HttpStatusCode.BadRequest =>
                    "Ogiltigt vin-ID.",

                _ =>
                    "Det gick inte att ta bort bilden från servern."
            });
        }
        catch (OperationCanceledException)
        {
            ShowErrorMessage(
                "Servern tog för lång tid på sig att svara.");
        }
        catch (Exception)
        {
            ShowErrorMessage("Det gick inte att ta bort bilden.");
        }
        finally
        {
            IsRemovingImage = false;
            StopLoading();
        }
    }

    // Save wine and manage editor state

    [RelayCommand]
    private async Task SaveWineAsync()
    {
        if (!IsEditorEnabled)
            return;

        StartLoading(
            IsEditMode
                ? "Sparar ändringar..."
                : "Sparar vin...");

        try
        {
            await SaveWineCoreAsync();
        }
        finally
        {
            StopLoading();
        }
    }

    // Create or update wine through the Web API

    private async Task SaveWineCoreAsync()
    {
        ClearStatusMessages();

        if (IsEditMode && _editingWine is null)
        {
            ShowErrorMessage("Det finns inget vin att uppdatera.");
            return;
        }

        if (!ValidateWineInputs(
            out int year,
            out decimal percentage))
        {
            return;
        }

        try
        {
            using FileStream? imageStream =
                SelectedImagePath is null
                    ? null
                    : File.OpenRead(SelectedImagePath);

            string? imageFileName =
                SelectedImagePath is null
                    ? null
                    : Path.GetFileName(SelectedImagePath);

            var request = new SaveWineRequest
            {
                WineId = IsEditMode ? _editingWine!.WineId : null,
                WineName = WineName,
                WineDescription = WineDescription,
                WineProducer = WineProducer,
                WineCountry = WineCountry,
                WineRegion = WineRegion,
                WineType = SelectedWineType,

                CustomWineType = IsCustomWineTypeVisible
                    ? CustomWineType
                    : null,

                WineGrape = WineGrape,
                WineYear = year,
                AlcoholPercentage = percentage,
                RecommendedFood = RecommendedFood,
                ImageStream = imageStream,
                ImageFileName = imageFileName,
                IsFineWine = IsFineWine
            };

            var response = await _wineApiClient.SaveWineAsync(request);

            // Update existing wine
            if (IsEditMode)
            {
                if (response is null)
                {
                    ShowErrorMessage(
                        "Servern returnerade ingen vininformation.");

                    return;
                }

                _editingWine = response.ToDomain();

                CurrentImageReference = _editingWine.ImageReference;
                SelectedImagePath = null;

                SelectedImageName =
                    string.IsNullOrWhiteSpace(CurrentImageReference)
                        ? "Ingen bild vald"
                        : "Bild sparad – välj en ny bild för att ersätta";

                OnPropertyChanged(nameof(CanRemoveSavedImage));

                ClearValidationErrors();

                ShowSuccessMessage("Ändringarna har sparats!");
            }
            else
            {
                // New wine successfully created
                ResetForm();

                ShowSuccessMessage("Vinet har sparats!");
            }
        }
        catch (HttpRequestException exception)
        {
            ShowErrorMessage(exception.StatusCode switch
            {
                HttpStatusCode.BadRequest =>
                    "Kontrollera vinets uppgifter och bildformat.",

                HttpStatusCode.NotFound =>
                    "Vinet kunde inte hittas.",

                HttpStatusCode.RequestEntityTooLarge =>
                    "Bilden får vara högst 10 MB.",

                _ =>
                    "Kunde inte bekräfta att vinet sparades. " +
                    "Kontrollera vinlistan innan du försöker igen."
            });
        }
        catch (OperationCanceledException)
        {
            ShowErrorMessage(
                "Anropet avbröts. Kontrollera vinlistan innan du försöker igen.");
        }
        catch (InvalidDataException)
        {
            ShowErrorMessage(
                "Bilden måste vara en giltig JPG- eller PNG-fil och högst 10 MB.");
        }
        catch (ArgumentException)
        {
            ShowErrorMessage(
                "Kontrollera vinets uppgifter och bildformat.");
        }
        catch (IOException)
        {
            ShowErrorMessage(
                "Det gick inte att läsa bildfilen.");
        }
        catch (Exception)
        {
            ShowErrorMessage("Det gick inte att spara vinet.");
        }
    }

    // Reset form

    private void ResetForm()
    {
        ClearValidationErrors();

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