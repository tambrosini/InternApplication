using Microsoft.EntityFrameworkCore;

namespace ToDoList;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        options.UseInMemoryDatabase("ToDoDatabase");
    }
    
    public DbSet<ToDoItem> ToDoItems { get; set; }
}