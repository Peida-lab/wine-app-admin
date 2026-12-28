using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Diagnostics;
using System.Net.Http;
using WineApp.Application;
using WineApp.Infrastructure;
using WineApp.Infrastructure.Data;
using WineApp.Presentation.Navigation;
using WineApp.Presentation.Pages;
using WineApp.Presentation.Services.Api;
using WineApp.Presentation.ViewModels;

namespace WineApp.Presentation;

public partial class App : Microsoft.UI.Xaml.Application
{
    private readonly IServiceProvider _serviceProvider;
    private Window? _window;

    // Shared HTTP client for API requests and images
    internal HttpClient ApiHttpClient =>
        _serviceProvider.GetRequiredService<HttpClient>();

    public App()
    {
        InitializeComponent();

        ServiceCollection services = new();

        // Application services
        services.AddApplication();

        // Infrastructure services
        services.AddInfrastructure();

        // API client
        services.AddSingleton(new HttpClient
        {
            BaseAddress = new Uri("https://localhost:7155/"),
            Timeout = TimeSpan.FromSeconds(30)
        });

        services.AddSingleton<IWineApiClient, WineApiClient>();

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

    protected override async void OnLaunched(
        LaunchActivatedEventArgs args)
    {
        try
        {
            // Initialize database before starting the application
            await _serviceProvider.InitializeDatabaseAsync();
        }
        catch (Exception exception)
        {
            Debug.WriteLine(exception);

            _window = new Window
            {
                Title = "Smak Wines – Databasfel",

                Content = new TextBlock
                {
                    Text = "Det gick inte att starta databasen.\n" +
                           "Kontrollera databasfilen och försök igen.",

                    Margin = new Thickness(30),
                    FontSize = 16,
                    TextWrapping = TextWrapping.Wrap
                }
            };

            _window.Activate();
            return;
        }

        // Start application
        _window = _serviceProvider.GetRequiredService<MainWindow>();
        _window.Activate();
    }
}