using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using System;
using System.Threading.Tasks;

namespace WineApp.Presentation.Controls;

public static class ConfirmationDialog
{
    public static async Task<bool> ShowDeleteAsync(
        XamlRoot xamlRoot,
        string title,
        string message,
        string confirmButtonText = "Ta bort")
    {
        var resources = Microsoft.UI.Xaml.Application.Current.Resources;

        var cardBackground =
            (Brush)resources["CardBackgroundBrush"];

        var pageBackground =
            (Brush)resources["PageBackgroundBrush"];

        var borderBrush =
            (Brush)resources["CardBorderBrush"];

        var headingBrush =
            (Brush)resources["HeadingBrush"];

        var bodyBrush =
            (Brush)resources["BodyTextBrush"];

        var errorBrush =
            (Brush)resources["ErrorBrush"];

        // Delete icon

        var deleteIcon = new FontIcon
        {
            Glyph = "\uE74D",
            FontSize = 22,
            Foreground = errorBrush,
            VerticalAlignment = VerticalAlignment.Center
        };

        // Dialog title

        var titleText = new TextBlock
        {
            Text = title,
            FontSize = 21,
            FontWeight = Microsoft.UI.Text.FontWeights.SemiBold,
            Foreground = headingBrush,
            VerticalAlignment = VerticalAlignment.Center,
            TextWrapping = TextWrapping.Wrap
        };

        var titlePanel = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing = 12
        };

        titlePanel.Children.Add(deleteIcon);
        titlePanel.Children.Add(titleText);

        // Dialog content

        var messageText = new TextBlock
        {
            Text = message,
            FontSize = 14,
            Foreground = bodyBrush,
            TextWrapping = TextWrapping.Wrap,
            LineHeight = 22,
            MaxWidth = 390
        };

        // Dialog

        var dialog = new ContentDialog
        {
            XamlRoot = xamlRoot,

            Title = titlePanel,
            Content = messageText,

            Background = cardBackground,
            BorderBrush = borderBrush,
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(14),

            PrimaryButtonText = confirmButtonText,
            CloseButtonText = "Avbryt",

            PrimaryButtonStyle =
                (Style)resources["DeleteButtonStyle"],

            CloseButtonStyle =
                (Style)resources["PrimaryButtonStyle"],

            DefaultButton = ContentDialogButton.Close
        };

        // Match application colors

        dialog.Resources["ContentDialogBackground"] =
            cardBackground;

        dialog.Resources["ContentDialogTopOverlay"] =
            cardBackground;

        dialog.Resources["ContentDialogCommandSpaceBackground"] =
            pageBackground;

        dialog.Resources["ContentDialogBorderBrush"] =
            borderBrush;

        dialog.Resources["ContentDialogSeparatorBorderBrush"] =
            borderBrush;

        dialog.Resources["ContentDialogCornerRadius"] =
            new CornerRadius(14);

        // Default button gold theme

        dialog.Resources["AccentButtonStyle"] =
            (Style)resources["PrimaryButtonStyle"];

        dialog.Resources["AccentButtonBackground"] =
            (Brush)resources["FineWineBorderBrush"];

        dialog.Resources["AccentButtonBackgroundPointerOver"] =
            (Brush)resources["SmakGoldBrush"];

        dialog.Resources["AccentButtonBackgroundPressed"] =
            (Brush)resources["GoldPressedBrush"];

        dialog.Resources["AccentButtonForeground"] =
            (Brush)resources["SmakCharcoalBrush"];

        dialog.Resources["AccentButtonForegroundPointerOver"] =
            (Brush)resources["SmakCharcoalBrush"];

        dialog.Resources["AccentButtonForegroundPressed"] =
            (Brush)resources["SmakCharcoalBrush"];

        dialog.Resources["AccentButtonBorderBrush"] =
            (Brush)resources["FineWineBorderBrush"];

        dialog.Resources["AccentButtonBorderBrushPointerOver"] =
            (Brush)resources["SmakGoldBrush"];

        dialog.Resources["AccentButtonBorderBrushPressed"] =
            (Brush)resources["GoldPressedBrush"];

        var result = await dialog.ShowAsync();

        return result == ContentDialogResult.Primary;
    }
}