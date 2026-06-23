namespace MyWebApi.DTOs;

public class AuthResponse
{
    public int UserId { get; set; }
    public string Username { get; set; } = null!;
    public string Role { get; set; } = null!;
    public string AccessToken { get; set; } = null!;
    public string RefreshToken { get; set; } = null!;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}