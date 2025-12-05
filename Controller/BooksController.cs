using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;

namespace University_Library_Portal.Controller;

[ApiController]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{
    // GET all books (no auth!)
    [HttpGet]
    public IActionResult GetAll()
    {
        List<object> books = [];
        using var con = DbHelper.GetConnection();
        con.Open();
        var cmd = new SqliteCommand("SELECT * FROM Books", con);
        var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            books.Add(new
            {
                Id = reader["Id"],
                Title = reader["Title"],
                Author = reader["Author"],
                Price = reader["Price"]
            });
        }

        return Ok(books);
    }

    // Vulnerable insert (no sanitization)
    [HttpPost("add")]
    public IActionResult AddBook(string title, string author, string price)
    {
        using var con = DbHelper.GetConnection();
        con.Open();
        var sql = $"INSERT INTO Books (Title, Author, Price, IsHidden) VALUES ('{title}','{author}','{price}', '{0}')"; // vulnerable!
        var cmd = new SqliteCommand(sql, con);
        cmd.ExecuteNonQuery();

        return Ok("Inserted");
    }
}