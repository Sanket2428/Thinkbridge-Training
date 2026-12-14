
using FluentAssertions;
using QuotesApi.Abstractions;
using QuotesApi.Models;
using QuotesApi.Services;
using NSubstitute;

namespace Quotes.Tests.Unit.Auth;

public class CollectionItemServiceTests
{
    [Fact]

    public void AddItem_FixedClock_UsesClockTimestamp()
    {
        // Arrange
        var expectedTime = new DateTimeOffset(
            2026, 12, 9, 10, 30, 0, TimeSpan.Zero);

        var clock = Substitute.For<IClock>();
        clock.UtcNow.Returns(expectedTime);

        var service = new CollectionItemService(clock);
        var collection = new Collection("My Collection", 1, DateTimeOffset.UnixEpoch);

        // Act
        service.AddItem(collection, 101);

        // Assert
        collection.Items.Should().ContainSingle()
            .Which.AddedAt.Should().Be(expectedTime.UtcDateTime);
    }


    [Fact]
    public void AddItem_ClockChanges_UsesLatestTimestamp()
    {
        // Arrange
        var clock = new FakeClock(
            new DateTimeOffset(2026, 12, 9, 10, 0, 0, TimeSpan.Zero));

        var service = new CollectionItemService(clock);
        var collection = new Collection("My Collection", 1, DateTimeOffset.UnixEpoch);

        var expectedTime = new DateTimeOffset(
            2026, 12, 9, 11, 0, 0, TimeSpan.Zero);

        clock.UtcNow = expectedTime;

        // Act
        service.AddItem(collection, 102);

        // Assert
        collection.Items.Should().ContainSingle()
            .Which.AddedAt.Should().Be(expectedTime.UtcDateTime);
    }

    [Fact]
    public void AddItem_NonUtcClockOffset_StoresUtcTimestamp()
    {
        // Arrange
        var clockTime = new DateTimeOffset(
            2026, 12, 9, 16, 0, 0, TimeSpan.FromHours(5.5));

        var clock = new FakeClock(clockTime);
        var service = new CollectionItemService(clock);
        var collection = new Collection("My Collection", 1, DateTimeOffset.UnixEpoch);

        // Act
        service.AddItem(collection, 103);

        // Assert
        collection.Items.Should().ContainSingle()
            .Which.AddedAt.Should().Be(clockTime.UtcDateTime);
    }

    [Fact]
    public void RemoveItem_UsesClockTimestampForCollectionUpdate()
    {
        var expectedTime = new DateTimeOffset(
            2026, 12, 9, 12, 0, 0, TimeSpan.Zero);
        var clock = new FakeClock(expectedTime);
        var service = new CollectionItemService(clock);
        var collection = new Collection(
            "My Collection", 1, DateTimeOffset.UnixEpoch);
        collection.AddItem(104, DateTimeOffset.UnixEpoch);

        service.RemoveItem(collection, 104);

        collection.Items.Should().BeEmpty();
        collection.UpdatedAt.Should().Be(expectedTime);
    }

    private sealed class FakeClock : IClock
    {
        public DateTimeOffset UtcNow { get; set; }

        public FakeClock(DateTimeOffset utcNow)
        {
            UtcNow = utcNow;
        }
    }
}
