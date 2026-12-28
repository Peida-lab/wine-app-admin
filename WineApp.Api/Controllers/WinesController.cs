using Microsoft.AspNetCore.Mvc;
using WineApp.Api.DTOs;
using WineApp.Application.Wines;
using WineApp.Contracts.Wines;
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

    // POST: api/wines
    [HttpPost]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(12 * 1024 * 1024)]
    public async Task<IActionResult> CreateWine(
        [FromForm] CreateWineRequest request)
    {
        if (request.Image is { Length: 0 })
        {
            return BadRequest(new
            {
                message = "Bildfilen är tom."
            });
        }

        if (request.Image is { Length: > 10 * 1024 * 1024 })
        {
            return BadRequest(new
            {
                message = "Bilden får vara högst 10 MB."
            });
        }

        try
        {
            await using var imageStream =
                request.Image?.OpenReadStream();

            await wineService.AddWineAsync(
                wineName: request.WineName,
                wineDescription: request.WineDescription,
                wineProducer: request.WineProducer,
                wineCountry: request.WineCountry,
                wineRegion: request.WineRegion,
                wineType: request.WineType!.Value,
                customWineType: request.CustomWineType,
                wineGrape: request.WineGrape,
                wineYear: request.WineYear!.Value,
                alcoholPercentage: request.AlcoholPercentage!.Value,
                recommendedFood: request.RecommendedFood,
                imageStream: imageStream,
                imageFileName: request.Image?.FileName,
                isFineWine: request.IsFineWine);

            return StatusCode(StatusCodes.Status201Created, new
            {
                message = "Vinet har sparats."
            });
        }
        catch (ArgumentException exception)
        {
            return BadRequest(new
            {
                message = exception.Message
            });
        }
        catch (InvalidDataException exception)
        {
            return BadRequest(new
            {
                message = exception.Message
            });
        }
    }

    // PUT: api/wines/{id}
    [HttpPut("{id:guid}")]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(12 * 1024 * 1024)]
    public async Task<IActionResult> UpdateWine(
        Guid id,
        [FromForm] CreateWineRequest request)
    {
        var wine = await wineService.GetWineByIdAsync(id);

        if (wine is null)
        {
            return NotFound(new
            {
                message = "Vinet hittades inte."
            });
        }

        if (request.Image is { Length: 0 })
        {
            return BadRequest(new
            {
                message = "Bildfilen är tom."
            });
        }

        if (request.Image is { Length: > 10 * 1024 * 1024 })
        {
            return BadRequest(new
            {
                message = "Bilden får vara högst 10 MB."
            });
        }

        try
        {
            // Update wine information
            wine.WineName = new(request.WineName);
            wine.WineDescription = new(request.WineDescription);
            wine.WineProducer = new(request.WineProducer);
            wine.WineCountry = new(request.WineCountry);
            wine.WineRegion = request.WineRegion;
            wine.WineType = request.WineType!.Value;
            wine.CustomWineType = request.CustomWineType;
            wine.WineGrape = new(request.WineGrape);
            wine.WineYear = new(request.WineYear!.Value);
            wine.AlcoholPercentage = new(request.AlcoholPercentage!.Value);
            wine.RecommendedFood = request.RecommendedFood;
            wine.IsFineWine = request.IsFineWine;

            // Preserve existing image unless a new one is provided
            await using var imageStream =
                request.Image?.OpenReadStream();

            await wineService.UpdateWineAsync(
                wine,
                imageStream,
                request.Image?.FileName);

            return Ok(MapToResponse(wine));
        }
        catch (ArgumentException exception)
        {
            return BadRequest(new
            {
                message = exception.Message
            });
        }
        catch (InvalidDataException exception)
        {
            return BadRequest(new
            {
                message = exception.Message
            });
        }
    }

    // DELETE: api/wines/{id}
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteWine(Guid id)
    {
        if (id == Guid.Empty)
        {
            return BadRequest(new
            {
                message = "Ogiltigt vin-ID."
            });
        }

        var wine = await wineService.GetWineByIdAsync(id);

        if (wine is null)
        {
            return NotFound(new
            {
                message = "Vinet hittades inte."
            });
        }

        await wineService.DeleteWineAsync(id);

        return NoContent();
    }

    // DELETE: api/wines/{id}/image
    [HttpDelete("{id:guid}/image")]
    public async Task<IActionResult> DeleteWineImage(Guid id)
    {
        if (id == Guid.Empty)
        {
            return BadRequest(new
            {
                message = "Ogiltigt vin-ID."
            });
        }

        var wine = await wineService.GetWineByIdAsync(id);

        if (wine is null)
        {
            return NotFound(new
            {
                message = "Vinet hittades inte."
            });
        }

        await wineService.RemoveWineImageAsync(id);

        return NoContent();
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