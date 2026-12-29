using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Text.Json;
using WineApp.ApiClient;
using WineApp.ApiClient.Handlers;
using WineApp.Presentation.Configuration;
using WineApp.Presentation.Navigation;
using WineApp.Presentation.Pages;
using WineApp.Presentation.Security;
using WineApp.Presentation.ViewModels;

namespace WineApp.Presentation;

public partial class App : Microsoft.UI.Xaml.Application
{
    private readonly IServiceProvider? _serviceProvider;
    private readonly string? _configurationError;
    private Window? _window;

    // Shared HTTP client for API requests and images
    internal HttpClient ApiHttpClient =>
        _serviceProvider?.GetRequiredService<HttpClient>()
        ?? throw new InvalidOperationException(
            "API-klienten har inte konfigurerats.");

    public App()
    {
        InitializeComponent();

        ServiceCollection services = new();

        try
        {
            // Load and validate API configuration
            ApiSettings apiSettings = LoadApiSettings();

            services.AddSingleton(apiSettings);

            // Retrieve API key from Windows Credential Manager
            string apiKey = WindowsCredentialService.GetWriteApiKey();

            var baseAddress = new Uri(apiSettings.BaseAddress);

            // Configure API client with API key authentication
            services.AddSingleton<HttpClient>(_ =>
            {
                var handler = new ApiKeyHandler(apiKey, baseAddress);

                return new HttpClient(handler)
                {
                    BaseAddress = baseAddress,
                    Timeout = TimeSpan.FromSeconds(
                        apiSettings.TimeoutSeconds)
                };
            });

            services.AddSingleton<IWineApiClient, WineApiClient>();
        }
        catch (Exception exception)
        {
            Debug.WriteLine(exception);

            _configurationError =
                "Det gick inte att läsa API-konfigurationen.\n" +
                "Kontrollera appsettings.json och API-nyckeln " +
                "i Windows Credential Manager.";

            return;
        }

        // Navigation
        services.AddSingleton<INavigationService, NavigationService>();

        // ViewModels
        services.AddTransient<HomePageViewModel>();

        // Keep wine list state between navigations
        services.AddSingleton<WinesPageViewModel>();

        services.AddTransient<WineEditorViewModel>();
        services.AddTransient<WineDetailsViewModel>();

        // Pages
        services.AddTransient<HomePage>();
        services.AddTransient<WinesPage>();
        services.AddTransient<WineEditorPage>();
        services.AddTransient<WineDetailsPage>();

        // Main window
        services.AddSingleton<MainWindow>();

        _serviceProvider = services.BuildServiceProvider();
    }

    // Load API settings from appsettings.json
    private static ApiSettings LoadApiSettings()
    {
        string filePath = Path.Combine(
            AppContext.BaseDirectory,
            "appsettings.json");

        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException(
                "Konfigurationsfilen appsettings.json saknas.",
                filePath);
        }

        string json = File.ReadAllText(filePath);

        using JsonDocument document = JsonDocument.Parse(json);

        JsonElement apiSection = document.RootElement
            .GetProperty("ApiSettings");

        var settings = new ApiSettings
        {
            BaseAddress = apiSection
                .GetProperty("BaseAddress")
                .GetString()
                ?? throw new InvalidOperationException(
                    "API-adressen saknas."),

            TimeoutSeconds = apiSection
                .GetProperty("TimeoutSeconds")
                .GetInt32()
        };

        settings.Validate();

        return settings;
    }

    // Start application
    protected override void OnLaunched(
        LaunchActivatedEventArgs args)
    {
        if (_serviceProvider is null)
        {
            _window = new Window
            {
                Title = "Smak Wines – Konfigurationsfel",

                Content = new TextBlock
                {
                    Text = _configurationError
                        ?? "Ett konfigurationsfel har inträffat.",

                    Margin = new Thickness(30),
                    FontSize = 16,
                    TextWrapping = TextWrapping.Wrap
                }
            };

            _window.Activate();
            return;
        }

        _window = _serviceProvider.GetRequiredService<MainWindow>();
        _window.Activate();
    }
}