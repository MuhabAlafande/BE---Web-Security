using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.Data.Sqlite;

namespace University_Library_Portal.Controller;

[ApiController]
[Route("api/[controller]")]
public class BookSearchController : ControllerBase
{
    [HttpGet("search")]
    public IActionResult Search(string q)
    {
        List<object> books = [];
        using var con = DbHelper.GetConnection();
        con.Open();

        var sql = $"SELECT Id, Title, Author FROM Books WHERE Title LIKE '%{q}%' AND IsHidden = 0"; // vulnerable!
        var cmd = new SqliteCommand(sql, con);
        var reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            books.Add(new {
                Id = reader["Id"],
                Title = reader["Title"],
                Author = reader["Author"]
            });
        }

        return Ok(books);
    }
}