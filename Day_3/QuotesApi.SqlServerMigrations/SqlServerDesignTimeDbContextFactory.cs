using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using QuotesApi.Data;

namespace QuotesApi.SqlServerMigrations;

public sealed class SqlServerDesignTimeDbContextFactory
    : IDesignTimeDbContextFactory<ApplicationDbContext>
{
    public ApplicationDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlServer(
                "Server=localhost,1433;Database=QuotesDesignTime;User Id=sa;Password=Quotes_Test!Password_2026;TrustServerCertificate=True",
                sql => sql.MigrationsAssembly(
                    typeof(SqlServerDesignTimeDbContextFactory).Assembly.FullName))
            .Options;

        return new ApplicationDbContext(options);
    }
}
