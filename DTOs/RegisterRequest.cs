namespace MyWebApi.DTOs;

public class RegisterRequest
{
    public string Username { get; set; } = null!;
    public string Password { get; set; } = null!;
    public string Email { get; set; } = default!;
    public string Role { get; set; } = "User"; // default
}