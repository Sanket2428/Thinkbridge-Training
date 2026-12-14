using FluentAssertions;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using NSubstitute;
using QuotesApi.Abstractions;
using QuotesApi.Data;
using QuotesApi.Models;
using QuotesApi.Repositories;

namespace Quotes.Tests.Unit.Repositories;

public class QuoteRepositoryTests
{
    [Fact]
    public async Task UpdateAuthorAsync_ValidAuthor_PersistsNewAuthor()
    {
        await using var testContext = await RepositoryTestContext.CreateAsync();
        var quote = Quote.Create("Original Author", "Quote text", 1, DateTimeOffset.UnixEpoch).Value;
        await testContext.Repository.CreateAsync(quote, CancellationToken.None);

        var result = await testContext.Repository.UpdateAuthorAsync(
            quote.Id,
            "Updated Author",
            CancellationToken.None);

        result.Should().NotBeNull();
        result!.IsSuccess.Should().BeTrue();

        testContext.DbContext.ChangeTracker.Clear();
        var storedQuote = await testContext.DbContext.Quotes
            .SingleAsync(item => item.Id == quote.Id);
        storedQuote.Author.Should().Be("Updated Author");
    }

    [Fact]
    public async Task UpdateAuthorAsync_InvalidAuthor_ReturnsFailureWithoutChangingStoredQuote()
    {
        await using var testContext = await RepositoryTestContext.CreateAsync();
        var quote = Quote.Create("Original Author", "Quote text", 1, DateTimeOffset.UnixEpoch).Value;
        await testContext.Repository.CreateAsync(quote, CancellationToken.None);

        var result = await testContext.Repository.UpdateAuthorAsync(
            quote.Id,
            "!!!",
            CancellationToken.None);

        result.Should().NotBeNull();
        result!.IsSuccess.Should().BeFalse();
        result.Error!.Field.Should().Be("Author");

        testContext.DbContext.ChangeTracker.Clear();
        var storedQuote = await testContext.DbContext.Quotes
            .SingleAsync(item => item.Id == quote.Id);
        storedQuote.Author.Should().Be("Original Author");
    }

    private sealed class RepositoryTestContext : IAsyncDisposable
    {
        private readonly SqliteConnection _connection;

        private RepositoryTestContext(
            SqliteConnection connection,
            ApplicationDbContext dbContext,
            QuoteRepository repository)
        {
            _connection = connection;
            DbContext = dbContext;
            Repository = repository;
        }

        public ApplicationDbContext DbContext { get; }

        public QuoteRepository Repository { get; }

        public static async Task<RepositoryTestContext> CreateAsync()
        {
            var connection = new SqliteConnection("Data Source=:memory:");
            await connection.OpenAsync();
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;
            var dbContext = new ApplicationDbContext(options);
            await dbContext.Database.EnsureCreatedAsync();
            var logger = Substitute.For<ILogger<QuoteRepository>>();
            var repository = new QuoteRepository(
                dbContext, logger, Substitute.For<IClock>());
            return new RepositoryTestContext(connection, dbContext, repository);
        }

        public async ValueTask DisposeAsync()
        {
            await DbContext.DisposeAsync();
            await _connection.DisposeAsync();
        }
    }
}
