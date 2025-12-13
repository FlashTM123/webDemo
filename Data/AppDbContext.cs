using Microsoft.EntityFrameworkCore;
using webDemo.Model;

namespace webDemo.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
        
    }
    
    public DbSet<Category> categories { get; set; }
    public DbSet<Major> majors { get; set; }
}