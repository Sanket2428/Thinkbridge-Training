using QuotesApi.Endpoints;
using QuotesApi.Infrastructure;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddOpenApi();
builder.AddInfrastructure();

var app = builder.Build();
app.UseExceptionHandler();
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

await app.ApplyDatabaseMigrationsAsync(app.Lifetime.ApplicationStopping);
app.MapQuoteEndpoints();
app.MapCollectionEndpoints();

app.Run();
public partial class Program { }