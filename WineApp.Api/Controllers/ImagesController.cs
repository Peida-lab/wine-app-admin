using Microsoft.AspNetCore.Mvc;

namespace WineApp.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ImagesController : ControllerBase
{
    private readonly string _imagesFolder = Path.Combine(
        Environment.GetFolderPath(
            Environment.SpecialFolder.LocalApplicationData),
        "WineApp",
        "images");

    // GET: api/images/{fileName}
    [HttpGet("{fileName}")]
    public IActionResult GetImage(string fileName)
    {
        if (fileName.Length is not (36 or 37) ||
            !Guid.TryParseExact(fileName[..32], "N", out _))
        {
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
            return BadRequest(new
            {
                message = "Ogiltigt bildformat."
            });
        }

        string filePath = Path.Combine(_imagesFolder, fileName);

        if (!System.IO.File.Exists(filePath))
        {
            return NotFound(new
            {
                message = "Bilden hittades inte."
            });
        }

        return PhysicalFile(filePath, contentType);
    }
}