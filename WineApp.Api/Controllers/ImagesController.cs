using Microsoft.AspNetCore.Mvc;
using WineApp.Infrastructure.Configuration;

namespace WineApp.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ImagesController(
    WineStoragePaths storagePaths,
    ILogger<ImagesController> logger) : ControllerBase
{
    // GET: api/images/{fileName}
    [HttpGet("{fileName}")]
    public IActionResult GetImage(string fileName)
    {
        if (fileName.Length is not (36 or 37) ||
            !Guid.TryParseExact(fileName[..32], "N", out _))
        {
            logger.LogWarning(
                "Image request rejected due to invalid file name");

            return BadRequest(new
            {
                message = "Ogiltigt filnamn."
            });
        }

        string? contentType = fileName[32..].ToLowerInvariant() switch
        {
            ".jpg" or ".jpeg" => "image/jpeg",
            ".png" => "image/png",
            _ => null
        };

        if (contentType is null)
        {
            logger.LogWarning(
                "Image request rejected due to unsupported image format");

            return BadRequest(new
            {
                message = "Ogiltigt bildformat."
            });
        }

        string filePath = Path.Combine(
            storagePaths.ImagesFolder,
            fileName);

        if (!System.IO.File.Exists(filePath))
        {
            logger.LogWarning(
                "Image {FileName} was not found",
                fileName);

            return NotFound(new
            {
                message = "Bilden hittades inte."
            });
        }

        logger.LogDebug(
            "Serving image {FileName} with content type {ContentType}",
            fileName,
            contentType);

        return PhysicalFile(filePath, contentType);
    }
}