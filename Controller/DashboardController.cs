using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.Data.Sqlite;

namespace University_Library_Portal.Controller;

[ApiController]
[Route("api/[controller]")]
public class DashboardController : ControllerBase
{
    // No auth check — direct access
    [HttpGet("stats")]
    public IActionResult Stats()
    {
        using var con = DbHelper.GetConnection();
        con.Open();
        var cmd = new SqliteCommand("SELECT COUNT(*) AS TotalBooks FROM Books", con);

        var total = (long)cmd.ExecuteScalar()!;

        return Ok(new
        {
            totalBooks = total,
            adminSecretMessage = "No authorization protection!"
        });
    }
}