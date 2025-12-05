using Microsoft.AspNetCore.Identity;

namespace University_Library_Portal.Controller;

using Microsoft.AspNetCore.Mvc;

[Route("api/[controller]")]
[ApiController]
public class AuthController(SignInManager<IdentityUser> signInManager) : ControllerBase
{
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest dto)
    {
        var result = await signInManager.PasswordSignInAsync(
            dto.Username, dto.Password, false, false);

        if (!result.Succeeded)
            return Unauthorized("Invalid credentials");

        return Ok(new { message = "Login Successful", userId = result });
    }
}

public class LoginRequest
{
    public required string Username { get; init; }
    public required string Password { get; init; }
}