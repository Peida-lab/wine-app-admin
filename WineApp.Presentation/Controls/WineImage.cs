using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
using System;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Windows.Storage;
using Windows.Storage.Streams;

namespace WineApp.Presentation.Controls;

public class WineImage : Grid
{
    private readonly Image _image = new()
    {
        Stretch = Stretch.Uniform,
        Visibility = Visibility.Collapsed
    };

    private readonly SymbolIcon _placeholder = new(Symbol.Pictures)
    {
        HorizontalAlignment = HorizontalAlignment.Center,
        VerticalAlignment = VerticalAlignment.Center
    };

    private int _loadVersion;
    private CancellationTokenSource? _loadCancellation;

    public WineImage()
    {
        Children.Add(_placeholder);
        Children.Add(_image);

        Loaded += WineImage_Loaded;
        Unloaded += WineImage_Unloaded;

        _image.ImageFailed += (_, _) =>
        {
            ShowPlaceholder();
        };
    }

    // Filename stored in the database
    public string? ImageReference
    {
        get => (string?)GetValue(ImageReferenceProperty);
        set => SetValue(ImageReferenceProperty, value);
    }

    public static readonly DependencyProperty ImageReferenceProperty =
        DependencyProperty.Register(
            nameof(ImageReference),
            typeof(string),
            typeof(WineImage),
            new PropertyMetadata(null, OnImageChanged));

    // Absolute path of a newly selected image
    public string? SelectedImagePath
    {
        get => (string?)GetValue(SelectedImagePathProperty);
        set => SetValue(SelectedImagePathProperty, value);
    }

    public static readonly DependencyProperty SelectedImagePathProperty =
        DependencyProperty.Register(
            nameof(SelectedImagePath),
            typeof(string),
            typeof(WineImage),
            new PropertyMetadata(null, OnImageChanged));

    private static void OnImageChanged(
        DependencyObject sender,
        DependencyPropertyChangedEventArgs args)
    {
        if (sender is WineImage control && control.IsLoaded)
        {
            _ = control.LoadImageAsync();
        }
    }

    private void WineImage_Loaded(
        object sender,
        RoutedEventArgs e)
    {
        _ = LoadImageAsync();
    }

    private void WineImage_Unloaded(
        object sender,
        RoutedEventArgs e)
    {
        _loadVersion++;

        CancelImageLoading();

        ShowPlaceholder();
    }

    // Cancel previous image request
    private void CancelImageLoading()
    {
        _loadCancellation?.Cancel();
        _loadCancellation?.Dispose();
        _loadCancellation = null;
    }

    // Display placeholder
    private void ShowPlaceholder()
    {
        _image.Source = null;
        _image.Visibility = Visibility.Collapsed;
        _placeholder.Visibility = Visibility.Visible;
    }

    // Load image from local preview or Web API
    private async Task LoadImageAsync()
    {
        int currentVersion = ++_loadVersion;

        CancelImageLoading();

        _loadCancellation = new CancellationTokenSource();

        CancellationToken cancellationToken =
            _loadCancellation.Token;

        ShowPlaceholder();

        string? selectedImagePath = SelectedImagePath;
        string? imageReference = ImageReference;

        try
        {
            BitmapImage bitmap = new()
            {
                DecodePixelWidth = 500
            };

            // Preview a newly selected local image
            if (!string.IsNullOrWhiteSpace(selectedImagePath))
            {
                if (!File.Exists(selectedImagePath))
                    return;

                StorageFile file =
                    await StorageFile.GetFileFromPathAsync(
                        selectedImagePath);

                using IRandomAccessStream stream =
                    await file.OpenAsync(FileAccessMode.Read);

                await bitmap.SetSourceAsync(stream);
            }

            // Download a saved image from the Web API
            else if (!string.IsNullOrWhiteSpace(imageReference))
            {
                if (!IsValidImageReference(imageReference))
                    return;

                var httpClient = ((App)App.Current).ApiHttpClient;

                byte[] imageBytes =
                    await httpClient.GetByteArrayAsync(
                        $"api/images/{Uri.EscapeDataString(imageReference)}",
                        cancellationToken);

                cancellationToken.ThrowIfCancellationRequested();

                using var memoryStream = new MemoryStream(imageBytes);

                using IRandomAccessStream stream =
                    memoryStream.AsRandomAccessStream();

                await bitmap.SetSourceAsync(stream);
            }
            else
            {
                return;
            }

            // Prevent older requests from replacing newer images
            if (!IsLoaded ||
                currentVersion != _loadVersion ||
                cancellationToken.IsCancellationRequested)
            {
                return;
            }

            _image.Source = bitmap;
            _image.Visibility = Visibility.Visible;
            _placeholder.Visibility = Visibility.Collapsed;
        }
        catch (OperationCanceledException)
        {
            // Image request was cancelled or timed out
        }
        catch (Exception exception)
        {
            Debug.WriteLine(exception);

            if (currentVersion == _loadVersion)
            {
                ShowPlaceholder();
            }
        }
    }

    // Validate image reference before sending the request
    private static bool IsValidImageReference(string imageReference)
    {
        if (imageReference.Length is not (36 or 37))
            return false;

        if (!Guid.TryParseExact(
            imageReference[..32],
            "N",
            out _))
        {
            return false;
        }

        string extension =
            Path.GetExtension(imageReference).ToLowerInvariant();

        return extension is ".jpg" or ".jpeg" or ".png";
    }
}