using EFCoreLearning.Abstractions;
using EFCoreLearning.Data;
using EFCoreLearning.Infrastructure;
using Microsoft.EntityFrameworkCore;
using EFCoreLearning.Data.Seeding;
using EFCoreLearning.Repositories;
using EFCoreLearning.Repositories.Interfaces;
using EFCoreLearning.Services;
using EFCoreLearning.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<IClock, SystemClock>();
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<AppDbContext>(options => {
        options.UseSqlServer(connectionString, sqlOptions =>{ sqlOptions.CommandTimeout(120); });
        options.LogTo(Console.WriteLine, LogLevel.Information);
        options.EnableDetailedErrors();
        if (builder.Environment.IsDevelopment())
        {
            options.EnableSensitiveDataLogging();
        }
    });
builder.Services.AddScoped<ProductSeeder>();
builder.Services.AddControllers();
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IProductService, ProductService>();
var app = builder.Build();
app.MapControllers();
using (var scope = app.Services.CreateScope())
{
    var seeder = scope.ServiceProvider
        .GetRequiredService<ProductSeeder>();
    await seeder.SeedAsync();
}
app.MapGet("/database-check", async (AppDbContext context) =>
{
    var canConnect = await context.Database.CanConnectAsync();

    return Results.Ok(new
    {
        DatabaseConnected = canConnect
    });
});


app.MapGet("/", () => "Hello World!");
app.Run();