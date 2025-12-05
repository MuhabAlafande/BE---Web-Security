using Microsoft.Data.Sqlite;

namespace University_Library_Portal.Controller;

using Microsoft.AspNetCore.Mvc;

[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginRequest request)
    {
        var query = $"SELECT Id FROM Users WHERE Username='{request.Username}' AND Password='{request.Password}'";

        using var conn = DbHelper.GetConnection();
        conn.Open();

        using var cmd = new SqliteCommand(query, conn);
        var result = cmd.ExecuteScalar();

        if (result != null)
            return Ok(new { message = "Login Successful", userId = result });

        return Unauthorized("Invalid credentials");
    }
}

public class LoginRequest
{
    public required string Username { get; init; }
    public required string Password { get; init; }
}