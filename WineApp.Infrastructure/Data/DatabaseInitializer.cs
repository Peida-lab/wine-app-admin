using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace WineApp.Infrastructure.Data;

public static class DatabaseInitializer
{
    public static async Task InitializeDatabaseAsync(
        this IServiceProvider serviceProvider)
    {
        var contextFactory = serviceProvider
            .GetRequiredService<IDbContextFactory<WineDbContext>>();

        await using var context =
            await contextFactory.CreateDbContextAsync();

        // Apply pending migrations and create the database if needed
        await context.Database.MigrateAsync();
    }
}