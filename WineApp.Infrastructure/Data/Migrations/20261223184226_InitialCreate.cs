using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WineApp.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Wines",
                columns: table => new
                {
                    WineId = table.Column<Guid>(type: "TEXT", nullable: false),
                    WineName = table.Column<string>(type: "TEXT", nullable: false),
                    WineDescription = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: false),
                    WineProducer = table.Column<string>(type: "TEXT", nullable: false),
                    WineCountry = table.Column<string>(type: "TEXT", nullable: false),
                    WineRegion = table.Column<string>(type: "TEXT", nullable: true),
                    WineType = table.Column<string>(type: "TEXT", nullable: false),
                    CustomWineType = table.Column<string>(type: "TEXT", nullable: true),
                    IsFineWine = table.Column<bool>(type: "INTEGER", nullable: false),
                    WineGrape = table.Column<string>(type: "TEXT", nullable: false),
                    WineYear = table.Column<int>(type: "INTEGER", nullable: false),
                    AlcoholPercentage = table.Column<decimal>(type: "TEXT", nullable: false),
                    RecommendedFood = table.Column<string>(type: "TEXT", nullable: true),
                    ImageReference = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Wines", x => x.WineId);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Wines");
        }
    }
}
