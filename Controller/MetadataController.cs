using System.Net;
using Microsoft.AspNetCore.Mvc;

namespace University_Library_Portal.Controller;

[ApiController]
[Route("api/[controller]")]
public class MetadataController : ControllerBase
{
    [HttpGet("fetch")]
    public async Task<IActionResult> Fetch(string url)
    {
        // ❗ Intentionally vulnerable SSRF endpoint

        using var client = new HttpClient();

        try
        {
            var data = await client.GetStringAsync(url);
            return Ok(data);
        }
        catch (Exception ex)
        {
            return BadRequest($"Error fetching URL: {ex.Message}");
        }
    }
}