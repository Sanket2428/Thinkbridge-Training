
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using QuotesApi.Data;
using QuotesApi.Models;

namespace QuotesApi.Infrastructure;

public static class DevelopmentUserSeeder
{
    public static async Task SeedDevelopmentUserAsync(
        this WebApplication app,
        CancellationToken cancellationToken)
    {
        if (!app.Environment.IsDevelopment())
        {
            return;
        }

        var email = app.Configuration["SeedUser:Email"];
        var password = app.Configuration["SeedUser:Password"];

        if (string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(password))
        {
            return;
        }

        await using var scope = app.Services.CreateAsyncScope();

        var dbContext = scope.ServiceProvider
            .GetRequiredService<ApplicationDbContext>();

        var normalizedEmail = User.NormalizeEmail(email);

        if (await dbContext.Users.AnyAsync(
            user => user.Email == normalizedEmail,
            cancellationToken))
        {
            return;
        }

        dbContext.Users.Add(
            new User(
                normalizedEmail,
                BCrypt.Net.BCrypt.HashPassword(password)));

        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception)
            when (exception.InnerException is SqliteException
            {
                SqliteErrorCode: 19
            })
        {
            // Another startup may have inserted the same user.
            // Ignore only if that user now exists.
            dbContext.ChangeTracker.Clear();

            var userExists = await dbContext.Users.AnyAsync(
                user => user.Email == normalizedEmail,
                cancellationToken);

            if (!userExists)
            {
                throw;
            }
        }
    }
}
