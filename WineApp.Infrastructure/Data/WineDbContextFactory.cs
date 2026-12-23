using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace WineApp.Infrastructure.Data;

public class WineDbContextFactory
    : IDesignTimeDbContextFactory<WineDbContext>
{
    public WineDbContext CreateDbContext(string[] args)
    {
        // Get the application data directory
        string appDataPath = Environment.GetFolderPath(
            Environment.SpecialFolder.LocalApplicationData);

        // Create the WineApp directory if it does not exist
        string directoryPath = Path.Combine(
            appDataPath,
            "WineApp");

        Directory.CreateDirectory(directoryPath);

        // Database file location
        string databasePath = Path.Combine(
            directoryPath,
            "wines.db");

        // Configure SQLite
        var optionsBuilder =
            new DbContextOptionsBuilder<WineDbContext>();

        optionsBuilder.UseSqlite(
            $"Data Source={databasePath}");

        return new WineDbContext(optionsBuilder.Options);
    }
}