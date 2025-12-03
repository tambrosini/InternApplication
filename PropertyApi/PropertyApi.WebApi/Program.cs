using Microsoft.EntityFrameworkCore;
using PropertyApi.WebApi.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
    });
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddCors(options =>
{
    options.AddPolicy("CORS", corsPolicyBuilder => corsPolicyBuilder.AllowAnyOrigin()
        // Apply CORS policy for any type of origin  
        .AllowAnyMethod()
        // Apply CORS policy for any type of http methods  
        .AllowAnyHeader());
    // Apply CORS policy for any headers  
    //     .AllowCredentials());
    // // Apply CORS policy for all users  
});

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseInMemoryDatabase("ToDoDatabase"));

var app = builder.Build();

InitialiseDb(app);

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("CORS");

app.UseAuthorization();

app.MapControllers();

app.Run();
static void InitialiseDb(WebApplication app)
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetService<ApplicationDbContext>();

    if (db == null)
    {
        return;
    }

    List<HousingLocation> items = new List<HousingLocation>()
    {
        new HousingLocation()
        {
            Name = "Acme Fresh Start Housing",
            City = "Chicago",
            State = "IL",
            Photo = "https://angular.io/assets/images/tutorials/faa/bernard-hermant-CLKGGwIBTaY-unsplash.jpg",
            AvailableUnits = 4,
            Wifi = true,
            Laundry = true
        },
        new HousingLocation()
        {
            Name = "A113 Transitional Housing",
            City = "Santa Monica",
            State = "CA",
            Photo = "https://angular.io/assets/images/tutorials/faa/brandon-griggs-wR11KBaB86U-unsplash.jpg",
            AvailableUnits = 0,
            Wifi = false,
            Laundry = true
        },
        new HousingLocation()
        {
            Name = "Warm Beds Housing Support",
            City = "Juneau",
            State = "AK",
            Photo = "https://angular.io/assets/images/tutorials/faa/i-do-nothing-but-love-lAyXdl1-Wmc-unsplash.jpg",
            AvailableUnits = 1,
            Wifi = false,
            Laundry = false
        }
    };
    
    db.HousingLocations.AddRange(items);
    db.SaveChanges();
}