using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using WineApp.Application.Images;
using WineApp.Application.Wines.Interfaces;
using WineApp.Infrastructure.Data;
using WineApp.Infrastructure.Images;
using WineApp.Infrastructure.Wines;

namespace WineApp.Infrastructure;

public static class InfrastructureRegistrationExtensions
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services)
    {
        // Application data directory
        string folderPath = Path.Combine(
            Environment.GetFolderPath(
                Environment.SpecialFolder.LocalApplicationData),
            "WineApp");

        Directory.CreateDirectory(folderPath);

        // Database location
        string databasePath = Path.Combine(
            folderPath,
            "wines.db");

        // Image storage location
        string imagesFolder = Path.Combine(
            folderPath,
            "images");

        Directory.CreateDirectory(imagesFolder);

        // SQLite connection string
        string connectionString = new SqliteConnectionStringBuilder
        {
            DataSource = databasePath
        }.ToString();

        // Register Entity Framework Core
        services.AddDbContextFactory<WineDbContext>(options =>
        {
            options.UseSqlite(connectionString);
        });

        // Register wine repository
        services.AddSingleton<IWineRepository, SqliteWineRepository>();

        // Register image storage
        services.AddSingleton<IImageStorageService>(
            _ => new LocalImageStorageService(imagesFolder));

        return services;
    }
}