using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.Windows.Storage.Pickers;
using System;
using WineApp.Presentation.Controls;
using WineApp.Presentation.ViewModels;

namespace WineApp.Presentation.Pages;

public sealed partial class WineEditorPage : Page
{
    private readonly MainWindow _mainWindow;

    public WineEditorViewModel ViewModel { get; }

    public Guid? WineId { get; set; }

    public WineEditorPage(
        WineEditorViewModel viewModel,
        MainWindow mainWindow)
    {
        ViewModel = viewModel;
        _mainWindow = mainWindow;

        InitializeComponent();

        Loaded += WineEditorPage_Loaded;
    }

    // Load wine when the page opens
    private async void WineEditorPage_Loaded(
        object sender,
        RoutedEventArgs e)
    {
        await ViewModel.LoadWineAsync(WineId);
    }

    // Retry loading the selected wine
    private async void RetryLoad_Click(
        object sender,
        RoutedEventArgs e)
    {
        await ViewModel.LoadWineAsync(WineId);
    }

    // Select a new image
    private async void ChooseImage_Click(
        object sender,
        RoutedEventArgs e)
    {
        if (!ViewModel.IsEditorEnabled)
            return;

        try
        {
            var picker = new FileOpenPicker(
                _mainWindow.AppWindow.Id)
            {
                FileTypeFilter =
                {
                    ".jpg",
                    ".jpeg",
                    ".png"
                }
            };

            var file = await picker.PickSingleFileAsync();

            if (file is null)
                return;

            ViewModel.SetSelectedImage(file.Path);
        }
        catch (Exception)
        {
            ViewModel.ShowErrorMessage(
                "Det gick inte att välja bilden.");
        }
    }

    // Confirm image removal
    private async void RemoveImage_Click(
        object sender,
        RoutedEventArgs e)
    {
        if (!ViewModel.CanRemoveSavedImage)
            return;

        bool confirmed = await ConfirmationDialog.ShowDeleteAsync(
            XamlRoot,
            "Ta bort bild?",
            "Är du säker på att du vill ta bort bilden från vinet?\n\n" +
            "Bilden tas bort direkt och åtgärden kan inte ångras. " +
            "En eventuell nyvald bild rensas också.",
            "Ta bort bild");

        if (!confirmed)
            return;

        await ViewModel.RemoveWineImageAsync();
    }
}