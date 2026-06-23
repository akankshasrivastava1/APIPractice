using Microsoft.EntityFrameworkCore;
using MyWebApi.Model;
namespace MyWebApi.Data; 

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    { }
    public DbSet<User> Users { get; set; }
    public DbSet<Appointment> Appointments { get; set; }
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
}