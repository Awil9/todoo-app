using Microsoft.EntityFrameworkCore;
using TodoApp.Models;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<TodoItem> Tasks { get; set; }
}