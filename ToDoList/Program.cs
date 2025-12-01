using Microsoft.EntityFrameworkCore;
using ToDoList;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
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

app.UseAuthorization();

app.MapControllers();

app.Run();

static void InitialiseDb(WebApplication app)
{
    var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetService<ApplicationDbContext>();
    List<ToDoItem> items = new List<ToDoItem>()
    {
        new ToDoItem()
        {
            Id = 1, Title = "Create new Angular app",
            Description = "Create the basic angular app so I can build out a to do list."
        },
        new ToDoItem()
        {
            Id = 2, Title = "Create a GitHub repository",
            Description = "Create a repo for the current project, as well as a develop branch to work off."
        }
    };
    
    db.ToDoItems.AddRange(items);
    db.SaveChanges();
}