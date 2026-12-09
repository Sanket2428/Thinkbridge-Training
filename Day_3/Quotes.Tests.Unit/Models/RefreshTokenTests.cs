
using FluentAssertions;
using QuotesApi.Models;

namespace Quotes.Tests.Unit.Models;

public class RefreshTokenTests
{
    [Fact]
    public void Constructor_ValidInputs_CreatesRefreshToken()
    {
        // Arrange
        var familyId = Guid.NewGuid();
        var expiry = DateTime.UtcNow.AddDays(7);

        // Act
        var token = new RefreshToken("token123", 1, familyId, expiry);

        // Assert
        token.Token.Should().Be("token123");
        token.UserId.Should().Be(1);
        token.FamilyId.Should().Be(familyId);
        token.ExpiresAt.Should().Be(expiry);
        token.IsRevoked.Should().BeFalse();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void Constructor_InvalidToken_ThrowsArgumentException(string? value)
    {
        // Arrange
        var familyId = Guid.NewGuid();

        // Act
        Action act = () => new RefreshToken(
            value!, 1, familyId, DateTime.UtcNow.AddDays(7));

        // Assert
        act.Should().Throw<ArgumentException>();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Constructor_InvalidUserId_ThrowsArgumentException(int userId)
    {
        // Arrange
        var familyId = Guid.NewGuid();

        // Act
        Action act = () => new RefreshToken(
            "token123", userId, familyId, DateTime.UtcNow.AddDays(7));

        // Assert
        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void IsExpired_FutureExpiry_ReturnsFalse()
    {
        // Arrange
        var now = DateTime.UtcNow;
        var token = new RefreshToken(
            "token123", 1, Guid.NewGuid(), now.AddDays(1));

        // Act
        var result = token.IsExpired(now);

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void IsExpired_PastExpiry_ReturnsTrue()
    {
        // Arrange
        var now = DateTime.UtcNow;
        var token = new RefreshToken(
            "token123", 1, Guid.NewGuid(), now.AddDays(-1));

        // Act
        var result = token.IsExpired(now);

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public void IsExpired_ExactExpiryTime_ReturnsTrue()
    {
        // Arrange
        var expiry = DateTime.UtcNow;
        var token = new RefreshToken(
            "token123", 1, Guid.NewGuid(), expiry);

        // Act
        var result = token.IsExpired(expiry);

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public void Revoke_ActiveToken_SetsRevocationTime()
    {
        // Arrange
        var token = new RefreshToken(
            "token123", 1, Guid.NewGuid(), DateTime.UtcNow.AddDays(7));
        var revokedAt = DateTime.UtcNow;

        // Act
        token.Revoke(revokedAt);

        // Assert
        token.IsRevoked.Should().BeTrue();
        token.RevokedAt.Should().Be(revokedAt);
    }

    [Fact]
    public void Revoke_WithReplacement_SetsReplacementToken()
    {
        // Arrange
        var token = new RefreshToken(
            "token123", 1, Guid.NewGuid(), DateTime.UtcNow.AddDays(7));
        var revokedAt = DateTime.UtcNow;

        // Act
        token.Revoke(revokedAt, "replacement123");

        // Assert
        token.ReplacedByToken.Should().Be("replacement123");
        token.RevokedAt.Should().Be(revokedAt);
    }

    [Fact]
    public void Revoke_AlreadyRevokedToken_PreservesOriginalRevocation()
    {
        // Arrange
        var token = new RefreshToken(
            "token123", 1, Guid.NewGuid(), DateTime.UtcNow.AddDays(7));
        var firstRevocation = DateTime.UtcNow;
        token.Revoke(firstRevocation, "replacement123");

        // Act
        token.Revoke(firstRevocation.AddMinutes(5), "anotherToken");

        // Assert
        token.RevokedAt.Should().Be(firstRevocation);
        token.ReplacedByToken.Should().Be("replacement123");
    }
}
