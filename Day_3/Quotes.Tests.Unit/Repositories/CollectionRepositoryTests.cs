using FluentAssertions;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using NSubstitute;
using QuotesApi.Data;
using QuotesApi.Models;
using QuotesApi.Repositories;

namespace Quotes.Tests.Unit.Repositories;

public class CollectionRepositoryTests
{
    [Fact]
    public async Task GetByIdAsync_ExistingCollection_ReturnsCollectionWithItems()
    {
        await using var testContext = await RepositoryTestContext.CreateAsync();
        var collection = new Collection("Favorites", 1, DateTimeOffset.UnixEpoch);
        collection.AddItem(42, new DateTime(2026, 12, 10, 9, 0, 0, DateTimeKind.Utc));
        testContext.DbContext.Collections.Add(collection);
        await testContext.DbContext.SaveChangesAsync();
        var id = collection.Id;
        testContext.DbContext.ChangeTracker.Clear();

        var result = await testContext.Repository.GetByIdAsync(
            id,
            CancellationToken.None);

        result.Should().NotBeNull();
        result!.Id.Should().Be(id);
        result.Items.Should().ContainSingle().Which.QuoteId.Should().Be(42);
    }

    [Fact]
    public async Task GetByIdAsync_MissingCollection_ReturnsNull()
    {
        await using var testContext = await RepositoryTestContext.CreateAsync();

        var result = await testContext.Repository.GetByIdAsync(
            999,
            CancellationToken.None);

        result.Should().BeNull();
    }

    [Fact]
    public async Task AddAsync_NewCollection_SavesAndReturnsCollectionWithGeneratedId()
    {
        await using var testContext = await RepositoryTestContext.CreateAsync();
        var collection = new Collection("Favorites", 1, DateTimeOffset.UnixEpoch);

        var result = await testContext.Repository.AddAsync(
            collection,
            CancellationToken.None);

        result.Should().BeSameAs(collection);
        result.Id.Should().BeGreaterThan(0);
        (await testContext.DbContext.Collections.FindAsync(result.Id))
            .Should().NotBeNull();
    }

    [Fact]
    public async Task UpdateAsync_CollectionItemsChanged_PersistsUpdatedItems()
    {
        await using var testContext = await RepositoryTestContext.CreateAsync();
        var collection = new Collection("Favorites", 1, DateTimeOffset.UnixEpoch);
        await testContext.Repository.AddAsync(collection, CancellationToken.None);
        var id = collection.Id;
        testContext.DbContext.ChangeTracker.Clear();

        var existing = await testContext.DbContext.Collections
            .Include(item => item.Items)
            .SingleAsync(item => item.Id == id);
        existing.AddItem(73, new DateTime(2026, 12, 10, 10, 0, 0, DateTimeKind.Utc));

        await testContext.Repository.UpdateAsync(existing, CancellationToken.None);

        testContext.DbContext.ChangeTracker.Clear();
        var reloaded = await testContext.DbContext.Collections
            .Include(item => item.Items)
            .SingleAsync(item => item.Id == id);
        reloaded.Items.Should().ContainSingle()
            .Which.QuoteId.Should().Be(73);
    }

    [Fact]
    public async Task DeleteAsync_ExistingCollection_DeletesAndReturnsTrue()
    {
        await using var testContext = await RepositoryTestContext.CreateAsync();
        var collection = new Collection("Favorites", 1, DateTimeOffset.UnixEpoch);
        await testContext.Repository.AddAsync(collection, CancellationToken.None);

        var deleted = await testContext.Repository.DeleteAsync(
            collection.Id,
            CancellationToken.None);

        deleted.Should().BeTrue();
        (await testContext.DbContext.Collections.FindAsync(collection.Id))
            .Should().BeNull();
    }

    [Fact]
    public async Task DeleteAsync_MissingCollection_ReturnsFalse()
    {
        await using var testContext = await RepositoryTestContext.CreateAsync();

        var deleted = await testContext.Repository.DeleteAsync(
            999,
            CancellationToken.None);

        deleted.Should().BeFalse();
    }

    private sealed class RepositoryTestContext : IAsyncDisposable
    {
        private readonly SqliteConnection _connection;

        private RepositoryTestContext(
            SqliteConnection connection,
            ApplicationDbContext dbContext,
            CollectionRepository repository)
        {
            _connection = connection;
            DbContext = dbContext;
            Repository = repository;
        }

        public ApplicationDbContext DbContext { get; }

        public CollectionRepository Repository { get; }

        public static async Task<RepositoryTestContext> CreateAsync()
        {
            var connection = new SqliteConnection("Data Source=:memory:");
            await connection.OpenAsync();
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;
            var dbContext = new ApplicationDbContext(options);
            await dbContext.Database.EnsureCreatedAsync();
            var logger = Substitute.For<ILogger<CollectionRepository>>();
            var repository = new CollectionRepository(dbContext, logger);
            return new RepositoryTestContext(connection, dbContext, repository);
        }

        public async ValueTask DisposeAsync()
        {
            await DbContext.DisposeAsync();
            await _connection.DisposeAsync();
        }
    }
}
