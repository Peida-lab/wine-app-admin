using Microsoft.AspNetCore.Mvc;
using WineApp.Api.DTOs;
using WineApp.Application.Wines;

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

        var response = wines.Select(wine => new WineResponse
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
        }).ToList();

        return Ok(response);
    }
}