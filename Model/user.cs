namespace MyWebApi.Model;
public class User
{
    public int Id { get; set; }
    public string Username { get; set; } = null!;
    public string Password { get; set; } = null!;
    public string Email { get; set; } = null!;
    public DateTime CreatedAt { get; set; } 
    public string Role { get; set; } = null!;
    
}