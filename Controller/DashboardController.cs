using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace University_Library_Portal.Controller;

[ApiController]
[Route("api/[controller]")]
public class DashboardController(AppDbContext db) : ControllerBase
{
    // No auth check — direct access

    [HttpGet("stats")]
    public async Task<IActionResult> Stats()
    {
        var count = await db.Books.CountAsync();
        return Ok(new { books = count });
    }
}