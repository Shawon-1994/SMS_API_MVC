using InterviewMVC.Models.EntityModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using InterviewMVC.Services.Implementation;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private static List<User> users = new List<User>();

    private readonly TokenService _tokenService;
    private readonly PasswordService _passwordService;

    public AuthController(TokenService tokenService, PasswordService passwordService)
    {
        _tokenService = tokenService;
        _passwordService = passwordService;
    }

    // 🔥 Register
    [HttpPost("register")]
    public IActionResult Register(User user)
    {
        if (string.IsNullOrEmpty(user.UserName) || string.IsNullOrEmpty(user.Password))
            return BadRequest("Username & Password required");

        user.PasswordHash = _passwordService.HashPassword(user.Password);

        if (string.IsNullOrEmpty(user.Role))
            user.Role = "User";

        users.Add(user);

        return Ok("User Registered");
    }

    // 🔥 Login
    [HttpPost("login")]
    public IActionResult Login(User login)
    {
        var user = users.FirstOrDefault(u => u.UserName == login.UserName);

        if (user == null)
            return Unauthorized("Invalid username");

        // Password field দিয়ে check করবে না, PasswordHash দিয়ে করবে
        var isValid = _passwordService.VerifyPassword(user.PasswordHash, login.Password);

        if (!isValid)
            return Unauthorized("Invalid password");

        var token = _tokenService.GenerateToken(user.UserName, user.Role);

        return Ok(new { token });
    }

    [Authorize]
    [HttpGet("secure")]
    public IActionResult Secure() => Ok("Login user");

    [Authorize(Roles = "Admin")]
    [HttpGet("admin")]
    public IActionResult Admin() => Ok("Admin only");

    [Authorize(Roles = "Teacher")]
    [HttpGet("teacher")]
    public IActionResult Teacher() => Ok("Teacher only");
}