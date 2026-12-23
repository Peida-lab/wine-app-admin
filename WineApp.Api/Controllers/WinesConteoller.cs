using Microsoft.AspNetCore.Mvc;
using WineApp.Api.DTOs;
using WineApp.Application.Wines;
using WineApp.Domain.Wines.Models;

namespace WineApp.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class WinesController(IWineService wineService) : ControllerBase
{
    // GET: api/wines
    [HttpGet]
    public async Task<ActionResult<List<WineResponse>>> GetAllWines()
    {
        var wines = await wineService.GetAllWinesAsync();

        return Ok(wines.Select(MapToResponse).ToList());
    }

    // GET: api/wines/{id}
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<WineResponse>> GetWineById(Guid id)
    {
        var wine = await wineService.GetWineByIdAsync(id);

        if (wine is null)
        {
            return NotFound(new
            {
                message = "Vinet hittades inte."
            });
        }

        return Ok(MapToResponse(wine));
    }

    // Map domain model to response DTO
    private static WineResponse MapToResponse(Wine wine)
    {
        return new WineResponse
        {
            WineId = wine.WineId,
            WineName = wine.WineName.Value,
            WineDescription = wine.WineDescription.Value,
            WineProducer = wine.WineProducer.Value,
            WineCountry = wine.WineCountry.Value,
            WineRegion = wine.WineRegion,
            WineType = wine.WineType.ToString(),
            CustomWineType = wine.CustomWineType,
            WineGrape = wine.WineGrape.Value,
            WineYear = wine.WineYear.Value,
            AlcoholPercentage = wine.AlcoholPercentage.Value,
            RecommendedFood = wine.RecommendedFood,
            ImageReference = wine.ImageReference,
            IsFineWine = wine.IsFineWine
        };
    }
}