using FluentAssertions;
using NSubstitute;
using QuotesApi.Abstractions;
using QuotesApi.Models;
using QuotesApi.Repositories;
using QuotesApi.Services;

namespace Quotes.Tests.Unit.Services;

public class QuoteLikeServiceTests
{
    private const int QuoteId = 12;
    private const int UserId = 34;

    [Fact]
    public async Task LikeAsync_WhenUserHasNotLikedQuote_AddsLikeAndReturnsTrue()
    {
        var (repository, service, _) = CreateService();
        repository.UserExistsAsync(UserId, Arg.Any<CancellationToken>()).Returns(true);
        repository.QuoteExistsAsync(QuoteId, Arg.Any<CancellationToken>()).Returns(true);
        repository.LikeExistsAsync(QuoteId, UserId, Arg.Any<CancellationToken>()).Returns(false);

        var result = await service.LikeAsync(QuoteId, UserId, CancellationToken.None);

        result.Should().BeTrue();
        await repository.Received(1).AddLikeAsync(
            Arg.Is<QuoteLike>(like => like.QuoteId == QuoteId && like.UserId == UserId),
            CancellationToken.None);
    }

    [Fact]
    public async Task LikeAsync_WhenAlreadyLiked_ReturnsFalseWithoutAddingLike()
    {
        var (repository, service, _) = CreateService();
        repository.UserExistsAsync(UserId, Arg.Any<CancellationToken>()).Returns(true);
        repository.QuoteExistsAsync(QuoteId, Arg.Any<CancellationToken>()).Returns(true);
        repository.LikeExistsAsync(QuoteId, UserId, Arg.Any<CancellationToken>()).Returns(true);

        var result = await service.LikeAsync(QuoteId, UserId, CancellationToken.None);

        result.Should().BeFalse();
        await repository.DidNotReceive().AddLikeAsync(
            Arg.Any<QuoteLike>(),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task LikeAsync_WhenQuoteDoesNotExist_ThrowsWithoutAddingLike()
    {
        var (repository, service, _) = CreateService();
        repository.UserExistsAsync(UserId, Arg.Any<CancellationToken>()).Returns(true);
        repository.QuoteExistsAsync(QuoteId, Arg.Any<CancellationToken>()).Returns(false);

        var act = () => service.LikeAsync(QuoteId, UserId, CancellationToken.None);

        await act.Should().ThrowAsync<KeyNotFoundException>();
        await repository.DidNotReceive().AddLikeAsync(
            Arg.Any<QuoteLike>(),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task LikeAsync_WhenUserDoesNotExist_ThrowsWithoutAddingLike()
    {
        var (repository, service, _) = CreateService();
        repository.UserExistsAsync(UserId, Arg.Any<CancellationToken>()).Returns(false);

        var act = () => service.LikeAsync(QuoteId, UserId, CancellationToken.None);

        await act.Should().ThrowAsync<UnauthorizedAccessException>();
        await repository.DidNotReceive().AddLikeAsync(
            Arg.Any<QuoteLike>(),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task LikeAsync_UsesClockTimestampForCreatedLike()
    {
        var (repository, service, clock) = CreateService();
        var expectedTime = new DateTimeOffset(2026, 12, 14, 11, 0, 0, TimeSpan.Zero);
        clock.UtcNow.Returns(expectedTime);
        repository.UserExistsAsync(UserId, Arg.Any<CancellationToken>()).Returns(true);
        repository.QuoteExistsAsync(QuoteId, Arg.Any<CancellationToken>()).Returns(true);
        repository.LikeExistsAsync(QuoteId, UserId, Arg.Any<CancellationToken>()).Returns(false);

        await service.LikeAsync(QuoteId, UserId, CancellationToken.None);

        await repository.Received(1).AddLikeAsync(
            Arg.Is<QuoteLike>(like => like.LikedAt == expectedTime),
            CancellationToken.None);
    }

    [Fact]
    public async Task UnlikeAsync_WhenLikeExists_RemovesLikeAndReturnsTrue()
    {
        var (repository, service, _) = CreateService();
        repository.UserExistsAsync(UserId, Arg.Any<CancellationToken>()).Returns(true);
        repository.QuoteExistsAsync(QuoteId, Arg.Any<CancellationToken>()).Returns(true);
        repository.RemoveLikeAsync(QuoteId, UserId, Arg.Any<CancellationToken>()).Returns(true);

        var result = await service.UnlikeAsync(QuoteId, UserId, CancellationToken.None);

        result.Should().BeTrue();
        await repository.Received(1).RemoveLikeAsync(QuoteId, UserId, CancellationToken.None);
    }

    [Fact]
    public async Task UnlikeAsync_WhenLikeDoesNotExist_ReturnsFalse()
    {
        var (repository, service, _) = CreateService();
        repository.UserExistsAsync(UserId, Arg.Any<CancellationToken>()).Returns(true);
        repository.QuoteExistsAsync(QuoteId, Arg.Any<CancellationToken>()).Returns(true);
        repository.RemoveLikeAsync(QuoteId, UserId, Arg.Any<CancellationToken>()).Returns(false);

        var result = await service.UnlikeAsync(QuoteId, UserId, CancellationToken.None);

        result.Should().BeFalse();
        await repository.Received(1).RemoveLikeAsync(QuoteId, UserId, CancellationToken.None);
    }

    [Fact]
    public async Task UnlikeAsync_WhenQuoteDoesNotExist_ThrowsWithoutRemovingLike()
    {
        var (repository, service, _) = CreateService();
        repository.UserExistsAsync(UserId, Arg.Any<CancellationToken>()).Returns(true);
        repository.QuoteExistsAsync(QuoteId, Arg.Any<CancellationToken>()).Returns(false);

        var act = () => service.UnlikeAsync(QuoteId, UserId, CancellationToken.None);

        await act.Should().ThrowAsync<KeyNotFoundException>();
        await repository.DidNotReceive().RemoveLikeAsync(
            Arg.Any<int>(),
            Arg.Any<int>(),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task UnlikeAsync_WhenUserDoesNotExist_ThrowsWithoutRemovingLike()
    {
        var (repository, service, _) = CreateService();
        repository.UserExistsAsync(UserId, Arg.Any<CancellationToken>()).Returns(false);

        var act = () => service.UnlikeAsync(QuoteId, UserId, CancellationToken.None);

        await act.Should().ThrowAsync<UnauthorizedAccessException>();
        await repository.DidNotReceive().RemoveLikeAsync(
            Arg.Any<int>(),
            Arg.Any<int>(),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task GetStatusAsync_WhenUserLikedQuote_ReturnsCountAndLikedStatus()
    {
        var (repository, service, _) = CreateService();
        repository.UserExistsAsync(UserId, Arg.Any<CancellationToken>()).Returns(true);
        repository.QuoteExistsAsync(QuoteId, Arg.Any<CancellationToken>()).Returns(true);
        repository.GetLikeCountAsync(QuoteId, Arg.Any<CancellationToken>()).Returns(7);
        repository.LikeExistsAsync(QuoteId, UserId, Arg.Any<CancellationToken>()).Returns(true);

        var status = await service.GetStatusAsync(QuoteId, UserId, CancellationToken.None);

        status.Should().Be(new QuoteLikeStatus(7, true));
    }

    [Fact]
    public async Task GetStatusAsync_WhenUserHasNotLikedQuote_ReturnsCountAndNotLikedStatus()
    {
        var (repository, service, _) = CreateService();
        repository.UserExistsAsync(UserId, Arg.Any<CancellationToken>()).Returns(true);
        repository.QuoteExistsAsync(QuoteId, Arg.Any<CancellationToken>()).Returns(true);
        repository.GetLikeCountAsync(QuoteId, Arg.Any<CancellationToken>()).Returns(3);
        repository.LikeExistsAsync(QuoteId, UserId, Arg.Any<CancellationToken>()).Returns(false);

        var status = await service.GetStatusAsync(QuoteId, UserId, CancellationToken.None);

        status.Should().Be(new QuoteLikeStatus(3, false));
    }

    [Fact]
    public async Task GetStatusAsync_WhenQuoteDoesNotExist_ReturnsNull()
    {
        var (repository, service, _) = CreateService();
        repository.UserExistsAsync(UserId, Arg.Any<CancellationToken>()).Returns(true);
        repository.QuoteExistsAsync(QuoteId, Arg.Any<CancellationToken>()).Returns(false);

        var status = await service.GetStatusAsync(QuoteId, UserId, CancellationToken.None);

        status.Should().BeNull();
    }

    [Fact]
    public async Task GetStatusAsync_WhenUserDoesNotExist_ThrowsUnauthorizedAccessException()
    {
        var (repository, service, _) = CreateService();
        repository.UserExistsAsync(UserId, Arg.Any<CancellationToken>()).Returns(false);

        var act = () => service.GetStatusAsync(QuoteId, UserId, CancellationToken.None);

        await act.Should().ThrowAsync<UnauthorizedAccessException>();
    }

    private static (IQuoteLikeRepository Repository, QuoteLikeService Service, IClock Clock)
        CreateService()
    {
        var repository = Substitute.For<IQuoteLikeRepository>();
        var clock = Substitute.For<IClock>();
        return (repository, new QuoteLikeService(repository, clock), clock);
    }
}
