using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WineApp.Api.DTOs;
using WineApp.Application.Wines;
using WineApp.Contracts.Wines;
using WineApp.Domain.Wines.Models;

namespace WineApp.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class WinesController(
    IWineService wineService,
    ILogger<WinesController> logger) : ControllerBase
{
    // GET: api/wines
    [HttpGet]
    public async Task<ActionResult<List<WineResponse>>> GetAllWines()
    {
        var wines = await wineService.GetAllWinesAsync();

        var response = wines.Select(MapToResponse).ToList();

        logger.LogInformation(
            "Retrieved {WineCount} wines",
            response.Count);

        return Ok(response);
    }

    // GET: api/wines/{id}
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<WineResponse>> GetWineById(Guid id)
    {
        var wine = await wineService.GetWineByIdAsync(id);

        if (wine is null)
        {
            logger.LogWarning(
                "Wine with ID {WineId} was not found",
                id);

            return NotFound(new
            {
                message = "Vinet hittades inte."
            });
        }

        logger.LogInformation(
            "Retrieved wine with ID {WineId}",
            id);

        return Ok(MapToResponse(wine));
    }

    // POST: api/wines
    [Authorize]
    [HttpPost]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(12 * 1024 * 1024)]
    public async Task<IActionResult> CreateWine(
        [FromForm] CreateWineRequest request)
    {
        if (request.Image is { Length: 0 })
        {
            logger.LogWarning(
                "Wine creation rejected because the image file was empty");

            return BadRequest(new
            {
                message = "Bildfilen är tom."
            });
        }

        if (request.Image is { Length: > 10 * 1024 * 1024 })
        {
            logger.LogWarning(
                "Wine creation rejected because image size of {ImageSizeBytes} bytes exceeded the limit",
                request.Image.Length);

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

            logger.LogInformation(
                "Created wine {WineName} with image: {HasImage}",
                request.WineName,
                request.Image is not null);

            return StatusCode(StatusCodes.Status201Created, new
            {
                message = "Vinet har sparats."
            });
        }
        catch (ArgumentException exception)
        {
            logger.LogWarning(
                "Wine creation rejected due to validation failure: {ValidationError}",
                exception.Message);

            return BadRequest(new
            {
                message = exception.Message
            });
        }
        catch (InvalidDataException exception)
        {
            logger.LogWarning(
                "Wine creation rejected due to invalid data: {ValidationError}",
                exception.Message);

            return BadRequest(new
            {
                message = exception.Message
            });
        }
    }

    // PUT: api/wines/{id}
    [Authorize]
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
            logger.LogWarning(
                "Wine update rejected because wine with ID {WineId} was not found",
                id);

            return NotFound(new
            {
                message = "Vinet hittades inte."
            });
        }

        if (request.Image is { Length: 0 })
        {
            logger.LogWarning(
                "Wine update rejected for {WineId} because the image file was empty",
                id);

            return BadRequest(new
            {
                message = "Bildfilen är tom."
            });
        }

        if (request.Image is { Length: > 10 * 1024 * 1024 })
        {
            logger.LogWarning(
                "Wine update rejected for {WineId} because image size of {ImageSizeBytes} bytes exceeded the limit",
                id,
                request.Image.Length);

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

            logger.LogInformation(
                "Updated wine with ID {WineId}. New image provided: {HasNewImage}",
                id,
                request.Image is not null);

            return Ok(MapToResponse(wine));
        }
        catch (ArgumentException exception)
        {
            logger.LogWarning(
                "Wine update rejected for {WineId} due to validation failure: {ValidationError}",
                id,
                exception.Message);

            return BadRequest(new
            {
                message = exception.Message
            });
        }
        catch (InvalidDataException exception)
        {
            logger.LogWarning(
                "Wine update rejected for {WineId} due to invalid data: {ValidationError}",
                id,
                exception.Message);

            return BadRequest(new
            {
                message = exception.Message
            });
        }
    }

    // DELETE: api/wines/{id}
    [Authorize]
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteWine(Guid id)
    {
        if (id == Guid.Empty)
        {
            logger.LogWarning(
                "Wine deletion rejected because an empty wine ID was provided");

            return BadRequest(new
            {
                message = "Ogiltigt vin-ID."
            });
        }

        var wine = await wineService.GetWineByIdAsync(id);

        if (wine is null)
        {
            logger.LogWarning(
                "Wine deletion rejected because wine with ID {WineId} was not found",
                id);

            return NotFound(new
            {
                message = "Vinet hittades inte."
            });
        }

        await wineService.DeleteWineAsync(id);

        logger.LogInformation(
            "Deleted wine with ID {WineId}",
            id);

        return NoContent();
    }

    // DELETE: api/wines/{id}/image
    [Authorize]
    [HttpDelete("{id:guid}/image")]
    public async Task<IActionResult> DeleteWineImage(Guid id)
    {
        if (id == Guid.Empty)
        {
            logger.LogWarning(
                "Wine image deletion rejected because an empty wine ID was provided");

            return BadRequest(new
            {
                message = "Ogiltigt vin-ID."
            });
        }

        var wine = await wineService.GetWineByIdAsync(id);

        if (wine is null)
        {
            logger.LogWarning(
                "Wine image deletion rejected because wine with ID {WineId} was not found",
                id);

            return NotFound(new
            {
                message = "Vinet hittades inte."
            });
        }

        await wineService.RemoveWineImageAsync(id);

        logger.LogInformation(
            "Removed image from wine with ID {WineId}",
            id);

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