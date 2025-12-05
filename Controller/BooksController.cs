using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using University_Library_Portal.Models;

namespace University_Library_Portal.Controller;

[ApiController]
[Route("api/[controller]")]
public class BooksController(AppDbContext db) : ControllerBase
{
    [HttpGet("search")]
    public async Task<IActionResult> Search(string q)
    {
        var books = await db.Books
            .Where(b => b.Title.Contains(q) || b.Author.Contains(q))
            .ToListAsync();

        return Ok(books);
    }

    [HttpPost("add")]
    public async Task<IActionResult> Add(string title, string author, long price)
    {
        await db.Books.AddAsync(new Book{Title = title, Author = author, Price = price});
        await db.SaveChangesAsync();

        return Ok("Added");
    }
}