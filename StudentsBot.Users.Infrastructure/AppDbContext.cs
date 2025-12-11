using Microsoft.EntityFrameworkCore;
using StudentsBot.Users.Domain.Users;

namespace StudentsBot.Users.Infrastructure;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
        
    }
    
    public DbSet<User> Users { get; set; }
}