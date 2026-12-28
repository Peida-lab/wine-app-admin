using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using WineApp.Application.Images;
using WineApp.Application.Wines.Interfaces;
using WineApp.Infrastructure.Configuration;
using WineApp.Infrastructure.Data;
using WineApp.Infrastructure.Images;
using WineApp.Infrastructure.Wines;

namespace WineApp.Infrastructure;

public static class InfrastructureRegistrationExtensions
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services)
    {
        // Register storage paths
        services.AddSingleton<WineStoragePaths>(
            _ => new WineStoragePaths());

        // Register Entity Framework Core
        services.AddDbContextFactory<WineDbContext>(
            (serviceProvider, options) =>
            {
                var storagePaths = serviceProvider
                    .GetRequiredService<WineStoragePaths>();

                Directory.CreateDirectory(
                    storagePaths.RootFolder);

                string connectionString =
                    new SqliteConnectionStringBuilder
                    {
                        DataSource = storagePaths.DatabasePath
                    }.ToString();

                options.UseSqlite(connectionString);
            });

        // Register wine repository
        services.AddSingleton<IWineRepository, SqliteWineRepository>();

        // Register image storage
        services.AddSingleton<IImageStorageService>(
            serviceProvider =>
            {
                var storagePaths = serviceProvider
                    .GetRequiredService<WineStoragePaths>();

                Directory.CreateDirectory(
                    storagePaths.ImagesFolder);

                return new LocalImageStorageService(
                    storagePaths.ImagesFolder);
            });

        return services;
    }
}