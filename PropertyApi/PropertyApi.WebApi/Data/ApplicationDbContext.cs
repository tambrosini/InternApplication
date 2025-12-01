using Microsoft.EntityFrameworkCore;

namespace PropertyApi.WebApi.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }


    public DbSet<HousingLocation> HousingLocations { get; set; }
}