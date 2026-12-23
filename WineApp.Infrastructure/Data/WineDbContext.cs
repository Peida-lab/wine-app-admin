using Microsoft.EntityFrameworkCore;
using WineApp.Domain.Wines.Models;
using WineApp.Domain.Wines.ValueObjects;

namespace WineApp.Infrastructure.Data;

public class WineDbContext(
    DbContextOptions<WineDbContext> options)
    : DbContext(options)
{
    // Database table containing all wines
    public DbSet<Wine> Wines => Set<Wine>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Wine>(entity =>
        {
            // Table name
            entity.ToTable("Wines");

            // Primary key
            entity.HasKey(wine => wine.WineId);

            // Wine name
            entity.Property(wine => wine.WineName)
                .HasConversion(
                    name => name.Value,
                    value => new WineName(value))
                .IsRequired();

            // Description
            entity.Property(wine => wine.WineDescription)
                .HasConversion(
                    description => description.Value,
                    value => new WineDescription(value))
                .HasMaxLength(1000)
                .IsRequired();

            // Producer
            entity.Property(wine => wine.WineProducer)
                .HasConversion(
                    producer => producer.Value,
                    value => new WineProducer(value))
                .IsRequired();

            // Country
            entity.Property(wine => wine.WineCountry)
                .HasConversion(
                    country => country.Value,
                    value => new WineCountry(value))
                .IsRequired();

            // Region
            entity.Property(wine => wine.WineRegion)
                .IsRequired(false);

            // Wine type
            entity.Property(wine => wine.WineType)
                .HasConversion<string>()
                .IsRequired();

            // Custom wine type
            entity.Property(wine => wine.CustomWineType)
                .IsRequired(false);

            // Classification
            entity.Property(wine => wine.IsFineWine)
                .IsRequired();

            // Grape
            entity.Property(wine => wine.WineGrape)
                .HasConversion(
                    grape => grape.Value,
                    value => new WineGrape(value))
                .IsRequired();

            // Vintage
            entity.Property(wine => wine.WineYear)
                .HasConversion(
                    year => year.Value,
                    value => new WineYear(value))
                .IsRequired();

            // Alcohol percentage
            entity.Property(wine => wine.AlcoholPercentage)
                .HasConversion(
                    percentage => percentage.Value,
                    value => new WinePercentage(value))
                .IsRequired();

            // Recommended food
            entity.Property(wine => wine.RecommendedFood)
                .IsRequired(false);

            // Image reference
            entity.Property(wine => wine.ImageReference)
                .IsRequired(false);
        });
    }
}