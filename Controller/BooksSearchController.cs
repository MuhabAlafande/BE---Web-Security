using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace University_Library_Portal.Controller;

[ApiController]
[Route("api/[controller]")]
public class BookSearchController(AppDbContext db) : ControllerBase
{
    [HttpGet("search")]
    public async Task<IActionResult> Search(string q)
    {
        if (string.IsNullOrWhiteSpace(q))
            return BadRequest("Search term is required");

        var books = await db.Books
            .Where(b => b.Title.Contains(q) || b.Author.Contains(q) || b.Price.ToString().Contains(q))
            .ToListAsync();

        return Ok(books);
    }
}