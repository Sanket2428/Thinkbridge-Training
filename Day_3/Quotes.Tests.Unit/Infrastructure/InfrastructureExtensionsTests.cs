using FluentAssertions;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using QuotesApi.Data;
using QuotesApi.Infrastructure;

namespace Quotes.Tests.Unit.Infrastructure;

public class InfrastructureExtensionsTests
{
    [Fact]
    public void AddInfrastructure_MissingConnectionString_UsesLocalSqliteDatabase()
    {
        var builder = WebApplication.CreateBuilder();
        builder.Configuration.AddInMemoryCollection(
            new Dictionary<string, string?>
            {
                ["ConnectionStrings:Quotes"] = null
            });
        builder.AddInfrastructure();

        using var app = builder.Build();
        using var scope = app.Services.CreateScope();
        var dbContext = scope.ServiceProvider
            .GetRequiredService<ApplicationDbContext>();

        dbContext.Database.GetDbConnection().ConnectionString
            .Should().Be("Data Source=quotes.db");
    }
}
