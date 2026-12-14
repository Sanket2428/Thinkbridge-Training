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

public class QuoteLikeRepositoryTests
{
    private static readonly DateTimeOffset Timestamp =
        new(2026, 12, 14, 11, 0, 0, TimeSpan.Zero);

    [Fact]
    public async Task UserExistsAsync_ReturnsWhetherUserExists()
    {
        await using var testContext = await RepositoryTestContext.CreateAsync();
        var user = await testContext.CreateUserAsync();

        (await testContext.Repository.UserExistsAsync(user.Id, CancellationToken.None))
            .Should().BeTrue();
        (await testContext.Repository.UserExistsAsync(user.Id + 1, CancellationToken.None))
            .Should().BeFalse();
    }

    [Fact]
    public async Task QuoteExistsAsync_ExcludesMissingAndSoftDeletedQuotes()
    {
        await using var testContext = await RepositoryTestContext.CreateAsync();
        var user = await testContext.CreateUserAsync();
        var quote = await testContext.CreateQuoteAsync(user.Id);

        (await testContext.Repository.QuoteExistsAsync(quote.Id, CancellationToken.None))
            .Should().BeTrue();
        (await testContext.Repository.QuoteExistsAsync(quote.Id + 1, CancellationToken.None))
            .Should().BeFalse();

        quote.Delete(Timestamp);
        await testContext.DbContext.SaveChangesAsync();

        (await testContext.Repository.QuoteExistsAsync(quote.Id, CancellationToken.None))
            .Should().BeFalse();
    }

    [Fact]
    public async Task LikeExistsAsync_ReturnsWhetherQuoteAndUserPairExists()
    {
        await using var testContext = await RepositoryTestContext.CreateAsync();
        var user = await testContext.CreateUserAsync();
        var quote = await testContext.CreateQuoteAsync(user.Id);
        await testContext.Repository.AddLikeAsync(
            new QuoteLike(quote.Id, user.Id, Timestamp),
            CancellationToken.None);

        (await testContext.Repository.LikeExistsAsync(quote.Id, user.Id, CancellationToken.None))
            .Should().BeTrue();
        (await testContext.Repository.LikeExistsAsync(quote.Id, user.Id + 1, CancellationToken.None))
            .Should().BeFalse();
    }

    [Fact]
    public async Task AddLikeAsync_PersistsLikeProperties()
    {
        await using var testContext = await RepositoryTestContext.CreateAsync();
        var user = await testContext.CreateUserAsync();
        var quote = await testContext.CreateQuoteAsync(user.Id);

        await testContext.Repository.AddLikeAsync(
            new QuoteLike(quote.Id, user.Id, Timestamp),
            CancellationToken.None);

        testContext.DbContext.ChangeTracker.Clear();
        var storedLike = await testContext.DbContext.QuoteLikes.SingleAsync();
        storedLike.QuoteId.Should().Be(quote.Id);
        storedLike.UserId.Should().Be(user.Id);
        storedLike.LikedAt.Should().Be(Timestamp);
    }

    [Fact]
    public async Task RemoveLikeAsync_RemovesExistingLikeAndReturnsTrue()
    {
        await using var testContext = await RepositoryTestContext.CreateAsync();
        var user = await testContext.CreateUserAsync();
        var quote = await testContext.CreateQuoteAsync(user.Id);
        await testContext.Repository.AddLikeAsync(
            new QuoteLike(quote.Id, user.Id, Timestamp),
            CancellationToken.None);

        var removed = await testContext.Repository.RemoveLikeAsync(
            quote.Id, user.Id, CancellationToken.None);

        removed.Should().BeTrue();
        (await testContext.DbContext.QuoteLikes.CountAsync()).Should().Be(0);
    }

    [Fact]
    public async Task RemoveLikeAsync_WhenLikeDoesNotExist_ReturnsFalse()
    {
        await using var testContext = await RepositoryTestContext.CreateAsync();
        var user = await testContext.CreateUserAsync();
        var quote = await testContext.CreateQuoteAsync(user.Id);

        var removed = await testContext.Repository.RemoveLikeAsync(
            quote.Id, user.Id, CancellationToken.None);

        removed.Should().BeFalse();
    }

    [Fact]
    public async Task GetLikeCountAsync_ReturnsCountAndZeroForQuoteWithoutLikes()
    {
        await using var testContext = await RepositoryTestContext.CreateAsync();
        var firstUser = await testContext.CreateUserAsync();
        var secondUser = await testContext.CreateUserAsync();
        var likedQuote = await testContext.CreateQuoteAsync(firstUser.Id);
        var emptyQuote = await testContext.CreateQuoteAsync(firstUser.Id);
        await testContext.Repository.AddLikeAsync(
            new QuoteLike(likedQuote.Id, firstUser.Id, Timestamp),
            CancellationToken.None);
        await testContext.Repository.AddLikeAsync(
            new QuoteLike(likedQuote.Id, secondUser.Id, Timestamp),
            CancellationToken.None);

        (await testContext.Repository.GetLikeCountAsync(likedQuote.Id, CancellationToken.None))
            .Should().Be(2);
        (await testContext.Repository.GetLikeCountAsync(emptyQuote.Id, CancellationToken.None))
            .Should().Be(0);
    }

    [Fact]
    public async Task QuoteLikes_RejectDuplicateUserAndQuotePair()
    {
        await using var testContext = await RepositoryTestContext.CreateAsync();
        var user = await testContext.CreateUserAsync();
        var quote = await testContext.CreateQuoteAsync(user.Id);
        testContext.DbContext.QuoteLikes.Add(new QuoteLike(quote.Id, user.Id, Timestamp));
        await testContext.DbContext.SaveChangesAsync();
        testContext.DbContext.ChangeTracker.Clear();

        testContext.DbContext.QuoteLikes.Add(
            new QuoteLike(quote.Id, user.Id, Timestamp.AddMinutes(1)));

        await Assert.ThrowsAsync<DbUpdateException>(
            () => testContext.DbContext.SaveChangesAsync());
    }

    [Fact]
    public async Task QuoteLikes_AllowDifferentUsersOnOneQuoteAndOneUserOnMultipleQuotes()
    {
        await using var testContext = await RepositoryTestContext.CreateAsync();
        var firstUser = await testContext.CreateUserAsync();
        var secondUser = await testContext.CreateUserAsync();
        var firstQuote = await testContext.CreateQuoteAsync(firstUser.Id);
        var secondQuote = await testContext.CreateQuoteAsync(firstUser.Id);
        testContext.DbContext.QuoteLikes.AddRange(
            new QuoteLike(firstQuote.Id, firstUser.Id, Timestamp),
            new QuoteLike(firstQuote.Id, secondUser.Id, Timestamp),
            new QuoteLike(secondQuote.Id, firstUser.Id, Timestamp));

        await testContext.DbContext.SaveChangesAsync();

        (await testContext.DbContext.QuoteLikes.CountAsync()).Should().Be(3);
    }

    [Fact]
    public async Task DeletingQuote_PhysicallyCascadesToItsLikes()
    {
        await using var testContext = await RepositoryTestContext.CreateAsync();
        var user = await testContext.CreateUserAsync();
        var quote = await testContext.CreateQuoteAsync(user.Id);
        await testContext.Repository.AddLikeAsync(
            new QuoteLike(quote.Id, user.Id, Timestamp),
            CancellationToken.None);

        testContext.DbContext.ChangeTracker.Clear();
        var storedQuote = await testContext.DbContext.Quotes
            .IgnoreQueryFilters()
            .SingleAsync(item => item.Id == quote.Id);
        testContext.DbContext.Quotes.Remove(storedQuote);
        await testContext.DbContext.SaveChangesAsync();

        (await testContext.DbContext.QuoteLikes.CountAsync()).Should().Be(0);
    }

    [Fact]
    public async Task DeletingUser_PhysicallyCascadesToTheirLikes()
    {
        await using var testContext = await RepositoryTestContext.CreateAsync();
        var user = await testContext.CreateUserAsync();
        var quote = await testContext.CreateQuoteAsync(user.Id);
        await testContext.Repository.AddLikeAsync(
            new QuoteLike(quote.Id, user.Id, Timestamp),
            CancellationToken.None);

        testContext.DbContext.ChangeTracker.Clear();
        var storedUser = await testContext.DbContext.Users.SingleAsync(item => item.Id == user.Id);
        testContext.DbContext.Users.Remove(storedUser);
        await testContext.DbContext.SaveChangesAsync();

        (await testContext.DbContext.QuoteLikes.CountAsync()).Should().Be(0);
    }

    private sealed class RepositoryTestContext : IAsyncDisposable
    {
        private readonly SqliteConnection _connection;

        private RepositoryTestContext(
            SqliteConnection connection,
            ApplicationDbContext dbContext,
            QuoteLikeRepository repository)
        {
            _connection = connection;
            DbContext = dbContext;
            Repository = repository;
        }

        public ApplicationDbContext DbContext { get; }

        public QuoteLikeRepository Repository { get; }

        public static async Task<RepositoryTestContext> CreateAsync()
        {
            var connection = new SqliteConnection("Data Source=:memory:");
            await connection.OpenAsync();
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;
            var dbContext = new ApplicationDbContext(options);
            await dbContext.Database.EnsureCreatedAsync();
            var repository = new QuoteLikeRepository(
                dbContext,
                Substitute.For<ILogger<QuoteLikeRepository>>());
            return new RepositoryTestContext(connection, dbContext, repository);
        }

        public async Task<User> CreateUserAsync()
        {
            var user = new User(
                $"{Guid.NewGuid():N}@example.com",
                "test-hash",
                Timestamp);
            DbContext.Users.Add(user);
            await DbContext.SaveChangesAsync();
            return user;
        }

        public async Task<Quote> CreateQuoteAsync(int ownerId)
        {
            var quote = Quote.Create("Author", "Quote text", ownerId, Timestamp).Value;
            DbContext.Quotes.Add(quote);
            await DbContext.SaveChangesAsync();
            return quote;
        }

        public async ValueTask DisposeAsync()
        {
            await DbContext.DisposeAsync();
            await _connection.DisposeAsync();
        }
    }
}
