using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using MyWebApi.Data;
using MyWebApi.DTOs;
using MyWebApi.Model;
using System.Security.Claims;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly ITokenService _tokenService;

    public AuthController(AppDbContext context, ITokenService tokenService)
    {
        _context = context;
        _tokenService = tokenService;
    }


    //  GET ALL USERS (ADMIN ONLY)
    [HttpGet("users")]
    [Authorize(Roles = "Admin")]
    public IActionResult GetAllUsers()
    {
        var users = _context.Users
            .Select(u => new UserResponse
            {
                Id = u.Id,
                Username = u.Username,
                Role = u.Role
            })
            .ToList();

        return Ok(users);
    }

    //  GET USER BY ID (ADMIN ONLY)
    [HttpGet("users/{id}")]
    [Authorize(Roles = "Admin")]
    public IActionResult GetUserById(int id)
    {
        var user = _context.Users
            .Where(u => u.Id == id)
            .Select(u => new UserResponse
            {
                Id = u.Id,
                Username = u.Username,
                Role = u.Role
            })
            .FirstOrDefault();

        if (user == null)
            return NotFound("User not found");

        return Ok(user);
    }

    [HttpPost("register")]
    public IActionResult Register(RegisterRequest request)
    {
        var user = new User
        {
            Username = request.Username,
            Password = request.Password, // hash later
            Email = request.Email,
            Role = request.Role,
            CreatedAt = DateTime.UtcNow
        };

        _context.Users.Add(user);
        _context.SaveChanges();

        return Ok("User registered successfully");
    }

    [HttpPost("login")]
    public IActionResult Login(LoginRequest request)
    {
        var user = _context.Users.FirstOrDefault(u =>
            u.Username == request.Username &&
            u.Password == request.Password);

        if (user == null)
            return Unauthorized("Invalid credentials");

        var accessToken = _tokenService.CreateAccessToken(user);
        var refreshToken = _tokenService.CreateRefreshToken(user.Id);

        _context.RefreshTokens.Add(refreshToken);
        _context.SaveChanges();

        var response = new AuthResponse
        {
            UserId = user.Id,
            Username = user.Username,
            Role = user.Role,
            AccessToken = accessToken,
            RefreshToken = refreshToken.Token
        };

        return Ok(response);
    }

    [HttpDelete("users/{id}")]
    [Authorize(Roles = "Admin")]
    public IActionResult DeleteUser(int id)
    {
        var user = _context.Users.Find(id);

        if (user == null)
            return NotFound("User not found");

        // ✅ Optional safety: prevent admin deleting self
        var loggedInUserId =
            int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        if (user.Id == loggedInUserId)
            return BadRequest("Admin cannot delete own account");

        // ✅ Optional: remove refresh tokens
        var refreshTokens = _context.RefreshTokens
            .Where(rt => rt.UserId == id);

        _context.RefreshTokens.RemoveRange(refreshTokens);

        _context.Users.Remove(user);
        _context.SaveChanges();

        return Ok("User deleted successfully");
    }

    [HttpPost("refresh")]
    public IActionResult Refresh([FromBody] string refreshToken)
    {
        var storedToken = _context.RefreshTokens
            .FirstOrDefault(x =>
                x.Token == refreshToken &&
                !x.IsRevoked &&
                x.ExpiryDate > DateTime.UtcNow);

        if (storedToken == null)
            return Unauthorized();

        var user = _context.Users.Find(storedToken.UserId)!;
        var newAccessToken = _tokenService.CreateAccessToken(user);

        return Ok(new { accessToken = newAccessToken });
    }
}