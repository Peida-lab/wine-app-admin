using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using WineApp.Domain.Wines.Enums;
using WineApp.Domain.Wines.Models;
using WineApp.Domain.Wines.ValueObjects;
using WineApp.Infrastructure.Data;
using WineApp.Infrastructure.Wines;

namespace WineApp.Test.Infrastructure.Wines;

public class SqliteWineRepositoryTests : IAsyncLifetime
{
    private readonly string _databasePath;
    private readonly ServiceProvider _serviceProvider;
    private readonly SqliteWineRepository _repository;

    public SqliteWineRepositoryTests()
    {
        // Create a unique database for each test
        _databasePath = Path.Combine(
            Path.GetTempPath(),
            $"WineAppTest_{Guid.NewGuid()}.db");

        var connectionString = new SqliteConnectionStringBuilder
        {
            DataSource = _databasePath,
            Pooling = false
        }.ToString();

        var services = new ServiceCollection();

        services.AddDbContextFactory<WineDbContext>(options =>
        {
            options.UseSqlite(connectionString);
        });

        _serviceProvider = services.BuildServiceProvider();

        var contextFactory = _serviceProvider
            .GetRequiredService<IDbContextFactory<WineDbContext>>();

        _repository = new SqliteWineRepository(contextFactory);
    }

    // Run before each test
    public async Task InitializeAsync()
    {
        await _serviceProvider.InitializeDatabaseAsync();
    }

    // Run after each test
    public async Task DisposeAsync()
    {
        await _serviceProvider.DisposeAsync();

        if (File.Exists(_databasePath))
        {
            File.Delete(_databasePath);
        }
    }

    // Test helper
    private static Wine CreateTestWine(
        string name = "Marqués de Riscal Reserva")
    {
        return new Wine
        {
            WineId = Guid.NewGuid(),
            WineName = new WineName(name),
            WineDescription = new WineDescription(
                "Ett fylligt rött vin med toner av mörka bär."),
            WineProducer = new WineProducer("Marqués de Riscal"),
            WineCountry = new WineCountry("Spanien"),
            WineRegion = "Rioja",
            WineType = WineType.Red,
            WineGrape = new WineGrape("Tempranillo"),
            WineYear = new WineYear(2020),
            AlcoholPercentage = new WinePercentage(14m),
            RecommendedFood = "Grillat kött",
            IsFineWine = true,
            ImageReference = "test-wine.jpg"
        };
    }

    // Database initialization

    [Fact]
    public async Task InitializeDatabaseAsync_ShouldCreateDatabase()
    {
        Assert.True(File.Exists(_databasePath));

        var factory = _serviceProvider
            .GetRequiredService<IDbContextFactory<WineDbContext>>();

        await using var context =
            await factory.CreateDbContextAsync();

        var appliedMigrations =
            await context.Database.GetAppliedMigrationsAsync();

        Assert.NotEmpty(appliedMigrations);

        var wines = await context.Wines.ToListAsync();

        Assert.Empty(wines);
    }

    [Fact]
    public async Task InitializeDatabaseAsync_ShouldPreserveExistingWines()
    {
        // Arrange
        var wine = CreateTestWine();

        await _repository.AddWineAsync(wine);

        // Act
        await _serviceProvider.InitializeDatabaseAsync();

        // Assert
        var savedWine =
            await _repository.GetWineByIdAsync(wine.WineId);

        Assert.NotNull(savedWine);
        Assert.Equal(wine.WineId, savedWine.WineId);
    }

    // Create

    [Fact]
    public async Task AddWineAsync_ShouldSaveWineToDatabase()
    {
        // Arrange
        var wine = CreateTestWine();

        // Act
        await _repository.AddWineAsync(wine);

        // Assert
        var wines = await _repository.GetAllWinesAsync();

        Assert.Single(wines);
        Assert.Equal(wine.WineId, wines[0].WineId);
    }

    // Read

    [Fact]
    public async Task GetAllWinesAsync_ShouldReturnAllWines()
    {
        // Arrange
        var firstWine = CreateTestWine("Tignanello");
        var secondWine = CreateTestWine("Penfolds Bin 28");
        var thirdWine = CreateTestWine("Marqués de Riscal");

        await _repository.AddWineAsync(firstWine);
        await _repository.AddWineAsync(secondWine);
        await _repository.AddWineAsync(thirdWine);

        // Act
        var wines = await _repository.GetAllWinesAsync();

        // Assert
        Assert.Equal(3, wines.Count);

        Assert.Equal(firstWine.WineId, wines[0].WineId);
        Assert.Equal(secondWine.WineId, wines[1].WineId);
        Assert.Equal(thirdWine.WineId, wines[2].WineId);
    }

    [Fact]
    public async Task GetAllWinesAsync_ShouldReturnEmptyList_WhenDatabaseIsEmpty()
    {
        // Act
        var wines = await _repository.GetAllWinesAsync();

        // Assert
        Assert.Empty(wines);
    }

    [Fact]
    public async Task GetWineByIdAsync_ShouldReturnCorrectWine()
    {
        // Arrange
        var wine = CreateTestWine();

        await _repository.AddWineAsync(wine);

        // Act
        var result =
            await _repository.GetWineByIdAsync(wine.WineId);

        // Assert
        Assert.NotNull(result);

        Assert.Equal(wine.WineId, result.WineId);
        Assert.Equal(wine.WineName.Value, result.WineName.Value);
        Assert.Equal(wine.WineDescription.Value, result.WineDescription.Value);
        Assert.Equal(wine.WineProducer.Value, result.WineProducer.Value);
        Assert.Equal(wine.WineCountry.Value, result.WineCountry.Value);
        Assert.Equal(wine.WineRegion, result.WineRegion);
        Assert.Equal(wine.WineType, result.WineType);
        Assert.Equal(wine.WineGrape.Value, result.WineGrape.Value);
        Assert.Equal(wine.WineYear.Value, result.WineYear.Value);
        Assert.Equal(wine.AlcoholPercentage.Value, result.AlcoholPercentage.Value);
        Assert.Equal(wine.RecommendedFood, result.RecommendedFood);
        Assert.Equal(wine.ImageReference, result.ImageReference);
        Assert.Equal(wine.IsFineWine, result.IsFineWine);
    }

    [Fact]
    public async Task GetWineByIdAsync_ShouldReturnNull_WhenWineDoesNotExist()
    {
        // Arrange
        var unknownId = Guid.NewGuid();

        // Act
        var result =
            await _repository.GetWineByIdAsync(unknownId);

        // Assert
        Assert.Null(result);
    }

    // Update

    [Fact]
    public async Task UpdateWineAsync_ShouldUpdateExistingWine()
    {
        // Arrange
        var wine = CreateTestWine();

        await _repository.AddWineAsync(wine);

        wine.WineName = new WineName("Updated Wine");
        wine.WineYear = new WineYear(2022);
        wine.AlcoholPercentage = new WinePercentage(13.5m);
        wine.IsFineWine = false;
        wine.WineRegion = "Rioja Alavesa";

        // Act
        await _repository.UpdateWineAsync(wine);

        // Assert
        var updatedWine =
            await _repository.GetWineByIdAsync(wine.WineId);

        Assert.NotNull(updatedWine);

        Assert.Equal("Updated Wine", updatedWine.WineName.Value);
        Assert.Equal(2022, updatedWine.WineYear.Value);
        Assert.Equal(13.5m, updatedWine.AlcoholPercentage.Value);
        Assert.False(updatedWine.IsFineWine);
        Assert.Equal("Rioja Alavesa", updatedWine.WineRegion);

        var wines = await _repository.GetAllWinesAsync();

        Assert.Single(wines);
    }

    [Fact]
    public async Task UpdateWineAsync_ShouldThrow_WhenWineDoesNotExist()
    {
        // Arrange
        var wine = CreateTestWine();

        // Act and Assert
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _repository.UpdateWineAsync(wine));
    }

    // Delete

    [Fact]
    public async Task DeleteWineAsync_ShouldDeleteExistingWine()
    {
        // Arrange
        var wine = CreateTestWine();

        await _repository.AddWineAsync(wine);

        // Act
        await _repository.DeleteWineAsync(wine.WineId);

        // Assert
        var result =
            await _repository.GetWineByIdAsync(wine.WineId);

        Assert.Null(result);

        var wines = await _repository.GetAllWinesAsync();

        Assert.Empty(wines);
    }

    [Fact]
    public async Task DeleteWineAsync_ShouldThrow_WhenWineDoesNotExist()
    {
        // Arrange
        var unknownId = Guid.NewGuid();

        // Act and Assert
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _repository.DeleteWineAsync(unknownId));
    }

    // Custom wine type

    [Fact]
    public async Task AddWineAsync_ShouldSaveCustomWineType()
    {
        // Arrange
        var wine = CreateTestWine();

        wine.WineType = WineType.Other;
        wine.CustomWineType = "Orangevin";

        // Act
        await _repository.AddWineAsync(wine);

        // Assert
        var result =
            await _repository.GetWineByIdAsync(wine.WineId);

        Assert.NotNull(result);
        Assert.Equal(WineType.Other, result.WineType);
        Assert.Equal("Orangevin", result.CustomWineType);
    }
}