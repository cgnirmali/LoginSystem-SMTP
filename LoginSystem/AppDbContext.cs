using LoginSystem.Models;

using Microsoft.EntityFrameworkCore;

namespace LoginSystem;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<UserOtp> UserOtps { get; set; }
}
