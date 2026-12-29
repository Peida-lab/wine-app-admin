using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using WineApp.Infrastructure.Configuration;

namespace WineApp.Test.Integration.Infrastructure;

public sealed class WineAppFactory : WebApplicationFactory<Program>
{
    public const string TestApiKey = "wineapp-integration-test-key";

    private readonly string _testFolder;

    public WineStoragePaths StoragePaths { get; }

    public WineAppFactory()
    {
        // Create a unique temporary folder for this test instance
        _testFolder = Path.Combine(
            Path.GetTempPath(),
            "WineAppIntegrationTests",
            Guid.NewGuid().ToString("N"));

        Directory.CreateDirectory(_testFolder);

        StoragePaths = new WineStoragePaths(_testFolder);
    }

    protected override void ConfigureWebHost(
        IWebHostBuilder builder)
    {
        // Use a dedicated test environment
        builder.UseEnvironment("Testing");

        // Configure an isolated API key for integration tests
        builder.ConfigureAppConfiguration((context, configuration) =>
        {
            configuration.AddInMemoryCollection(
                new Dictionary<string, string?>
                {
                    ["ApiSecurity:WriteApiKey"] = TestApiKey
                });
        });

        builder.ConfigureTestServices(services =>
        {
            // Remove the default storage configuration
            services.RemoveAll<WineStoragePaths>();

            // Register isolated test storage
            services.AddSingleton(StoragePaths);
        });
    }

    // Clean up temporary database and images
    public override async ValueTask DisposeAsync()
    {
        await base.DisposeAsync();

        // Release SQLite connections for this test database
        var connectionString = new SqliteConnectionStringBuilder
        {
            DataSource = StoragePaths.DatabasePath
        }.ToString();

        using (var connection = new SqliteConnection(connectionString))
        {
            SqliteConnection.ClearPool(connection);
        }

        // Delete the temporary test directory
        if (Directory.Exists(_testFolder))
        {
            Directory.Delete(_testFolder, recursive: true);
        }
    }
}