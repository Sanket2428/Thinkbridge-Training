
using System.Threading;
using FluentAssertions;
using Microsoft.AspNetCore.Builder;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using QuotesApi.Abstractions;
using QuotesApi.Data;
using QuotesApi.Infrastructure;
using QuotesApi.Models;

namespace Quotes.Tests.Unit.Infrastructure;

public class DevelopmentUserSeederTests
{
    private static readonly TestClock Clock = new();

    [Fact]
    public async Task SeedDevelopmentUserAsync_NonDevelopmentEnvironment_DoesNotCreateUser()
    {
        await using var host = await SeedTestHost.CreateAsync(
            environment: "Production",
            email: "seed@example.test",
            password: "password");

        await host.App.SeedDevelopmentUserAsync(
            CancellationToken.None,
            Clock);

        (await host.GetUsersAsync()).Should().BeEmpty();
    }

    [Fact]
    public async Task SeedDevelopmentUserAsync_MissingEmail_DoesNotCreateUser()
    {
        await using var host = await SeedTestHost.CreateAsync(
            email: null,
            password: "password");

        await host.App.SeedDevelopmentUserAsync(
            CancellationToken.None,
            Clock);

        (await host.GetUsersAsync()).Should().BeEmpty();
    }

    [Fact]
    public async Task SeedDevelopmentUserAsync_MissingPassword_DoesNotCreateUser()
    {
        await using var host = await SeedTestHost.CreateAsync(
            email: "seed@example.test",
            password: null);

        await host.App.SeedDevelopmentUserAsync(
            CancellationToken.None,
            Clock);

        (await host.GetUsersAsync()).Should().BeEmpty();
    }

    [Fact]
    public async Task SeedDevelopmentUserAsync_ValidCredentials_CreatesNormalizedUserWithHashedPassword()
    {
        const string password = "development-password";

        await using var host = await SeedTestHost.CreateAsync(
            email: "  Seed.User@Example.Test ",
            password: password);

        await host.App.SeedDevelopmentUserAsync(
            CancellationToken.None,
            Clock);

        var user = (await host.GetUsersAsync())
            .Should()
            .ContainSingle()
            .Subject;

        user.Email.Should().Be("seed.user@example.test");
        user.PasswordHash.Should().NotBe(password);

        BCrypt.Net.BCrypt.Verify(password, user.PasswordHash)
            .Should().BeTrue();

        user.CreatedAt.Should().Be(Clock.UtcNow);
    }

    [Fact]
    public async Task SeedDevelopmentUserAsync_UserAlreadyExists_DoesNotInsertDuplicate()
    {
        await using var host = await SeedTestHost.CreateAsync(
            email: "seed@example.test",
            password: "password");

        await host.AddUserAsync(
            new User(
                "seed@example.test",
                "existing-hash",
                Clock.UtcNow));

        await host.App.SeedDevelopmentUserAsync(
            CancellationToken.None,
            Clock);

        var users = await host.GetUsersAsync();

        users.Should().ContainSingle();
        users[0].PasswordHash.Should().Be("existing-hash");
    }

    [Fact]
    public async Task SeedDevelopmentUserAsync_ConcurrentDuplicateInsert_IsHandledWhenUserExists()
    {
        var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();

        var interceptor = new InsertConcurrentUserInterceptor(connection);

        await using var host = await SeedTestHost.CreateAsync(
            email: "seed@example.test",
            password: "password",
            interceptor: interceptor,
            connection: connection);

        var act = () => host.App.SeedDevelopmentUserAsync(
            CancellationToken.None,
            Clock);

        await act.Should().NotThrowAsync();

        (await host.GetUsersAsync())
            .Should()
            .ContainSingle()
            .Which.Email.Should().Be("seed@example.test");
    }

    [Fact]
    public async Task SeedDevelopmentUserAsync_ConstraintErrorWithoutInsertedUser_RethrowsUpdateException()
    {
        await using var host = await SeedTestHost.CreateAsync(
            email: "seed@example.test",
            password: "password");

        await host.ExecuteSqlAsync(
            "CREATE TRIGGER RejectUser BEFORE INSERT ON Users " +
            "BEGIN SELECT RAISE(ABORT, 'rejected'); END;");

        var act = () => host.App.SeedDevelopmentUserAsync(
            CancellationToken.None,
            Clock);

        await act.Should().ThrowAsync<DbUpdateException>();

        (await host.GetUsersAsync()).Should().BeEmpty();
    }

    [Fact]
    public async Task SeedDevelopmentUserAsync_CanceledToken_ThrowsOperationCanceledException()
    {
        await using var host = await SeedTestHost.CreateAsync(
            email: "seed@example.test",
            password: "password");

        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();

        var act = () => host.App.SeedDevelopmentUserAsync(
            cancellation.Token,
            Clock);

        await act.Should().ThrowAsync<OperationCanceledException>();
    }

    private sealed class TestClock : IClock
    {
        public DateTimeOffset UtcNow { get; } =
            new(2026, 12, 14, 10, 0, 0, TimeSpan.Zero);
    }

    private sealed class SeedTestHost : IAsyncDisposable
    {
        private readonly SqliteConnection _connection;

        private SeedTestHost(
            WebApplication app,
            SqliteConnection connection)
        {
            App = app;
            _connection = connection;
        }

        public WebApplication App { get; }

        public static async Task<SeedTestHost> CreateAsync(
            string environment = "Development",
            string? email = "seed@example.test",
            string? password = "password",
            IInterceptor? interceptor = null,
            SqliteConnection? connection = null)
        {
            connection ??= new SqliteConnection("Data Source=:memory:");

            if (connection.State != System.Data.ConnectionState.Open)
            {
                await connection.OpenAsync();
            }

            var builder = WebApplication.CreateBuilder(
                new WebApplicationOptions
                {
                    EnvironmentName = environment
                });

            builder.Configuration.AddInMemoryCollection(
                new Dictionary<string, string?>
                {
                    ["SeedUser:Email"] = email,
                    ["SeedUser:Password"] = password
                });

            builder.Services.AddDbContext<ApplicationDbContext>(
                options =>
                {
                    options.UseSqlite(connection);

                    if (interceptor is not null)
                    {
                        options.AddInterceptors(interceptor);
                    }
                });

            var app = builder.Build();

            await using (var scope = app.Services.CreateAsyncScope())
            {
                await scope.ServiceProvider
                    .GetRequiredService<ApplicationDbContext>()
                    .Database
                    .EnsureCreatedAsync();
            }

            return new SeedTestHost(app, connection);
        }

        public async Task<List<User>> GetUsersAsync()
        {
            await using var scope = App.Services.CreateAsyncScope();

            return await scope.ServiceProvider
                .GetRequiredService<ApplicationDbContext>()
                .Users
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task AddUserAsync(User user)
        {
            await using var scope = App.Services.CreateAsyncScope();

            var dbContext = scope.ServiceProvider
                .GetRequiredService<ApplicationDbContext>();

            dbContext.Users.Add(user);

            await dbContext.SaveChangesAsync();
        }

        public async Task ExecuteSqlAsync(string sql)
        {
            await using var scope = App.Services.CreateAsyncScope();

            await scope.ServiceProvider
                .GetRequiredService<ApplicationDbContext>()
                .Database
                .ExecuteSqlRawAsync(sql);
        }

        public async ValueTask DisposeAsync()
        {
            await App.DisposeAsync();
            await _connection.DisposeAsync();
        }
    }

    private sealed class InsertConcurrentUserInterceptor(
        SqliteConnection connection) : SaveChangesInterceptor
    {
        private int _inserted;

        public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(
            DbContextEventData eventData,
            InterceptionResult<int> result,
            CancellationToken cancellationToken = default)
        {
            if (Interlocked.Exchange(ref _inserted, 1) == 0)
            {
                var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                    .UseSqlite(connection)
                    .Options;

                await using var concurrentContext =
                    new ApplicationDbContext(options);

                concurrentContext.Users.Add(
                    new User(
                        "seed@example.test",
                        "concurrent-hash",
                        Clock.UtcNow));

                await concurrentContext.SaveChangesAsync(cancellationToken);
            }

            return result;
        }
    }
}
