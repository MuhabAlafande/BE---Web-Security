using System.Net;
using Microsoft.AspNetCore.Mvc;

namespace University_Library_Portal.Controller;

[ApiController]
[Route("api/[controller]")]
public class MetadataController : ControllerBase
{
    private static readonly string[] SafeDomains =
    {
        "https://openlibrary.org",
        "https://api.itbook.store"
    };

    [HttpGet("fetch")]
    public async Task<IActionResult> Fetch(string url)
    {
        if (!SafeDomains.Any(url.StartsWith))
            return BadRequest("Access denied");

        using var client = new HttpClient();
        var response = await client.GetStringAsync(url);

        return Ok(response);
    }
}