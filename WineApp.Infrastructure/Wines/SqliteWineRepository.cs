using Microsoft.EntityFrameworkCore;
using WineApp.Application.Wines.Interfaces;
using WineApp.Domain.Wines.Models;
using WineApp.Infrastructure.Data;

namespace WineApp.Infrastructure.Wines;

public class SqliteWineRepository(
    IDbContextFactory<WineDbContext> contextFactory)
    : IWineRepository
{
    private readonly IDbContextFactory<WineDbContext> _contextFactory =
        contextFactory;

    // Add a new wine
    public async Task AddWineAsync(Wine wine)
    {
        await using var context =
            await _contextFactory.CreateDbContextAsync();

        context.Wines.Add(wine);

        await context.SaveChangesAsync();
    }

    // Get all wines in insertion order
    public async Task<List<Wine>> GetAllWinesAsync()
    {
        await using var context =
            await _contextFactory.CreateDbContextAsync();

        return await context.Wines
            .FromSqlRaw("SELECT * FROM Wines ORDER BY rowid")
            .AsNoTracking()
            .ToListAsync();
    }

    // Get a specific wine by ID
    public async Task<Wine?> GetWineByIdAsync(Guid wineId)
    {
        await using var context =
            await _contextFactory.CreateDbContextAsync();

        return await context.Wines
            .AsNoTracking()
            .FirstOrDefaultAsync(wine => wine.WineId == wineId);
    }

    // Update an existing wine
    public async Task UpdateWineAsync(Wine wine)
    {
        await using var context =
            await _contextFactory.CreateDbContextAsync();

        var existingWine = await context.Wines
            .FirstOrDefaultAsync(w => w.WineId == wine.WineId);

        if (existingWine is null)
        {
            throw new InvalidOperationException("Wine not found.");
        }

        context.Entry(existingWine)
            .CurrentValues
            .SetValues(wine);

        await context.SaveChangesAsync();
    }

    // Delete a wine
    public async Task DeleteWineAsync(Guid wineId)
    {
        await using var context =
            await _contextFactory.CreateDbContextAsync();

        var wine = await context.Wines
            .FirstOrDefaultAsync(w => w.WineId == wineId);

        if (wine is null)
        {
            throw new InvalidOperationException("Wine not found.");
        }

        context.Wines.Remove(wine);

        await context.SaveChangesAsync();
    }
}