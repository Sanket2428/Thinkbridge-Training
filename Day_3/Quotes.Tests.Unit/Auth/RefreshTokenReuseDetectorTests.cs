
using FluentAssertions;
using QuotesApi.Auth;
using QuotesApi.Models;

namespace Quotes.Tests.Unit.Auth;

public class RefreshTokenReuseDetectorTests
{
    [Fact]
    public void IsReuseDetected_ActiveToken_ReturnsFalse()
    {
        // Arrange
        var token = new RefreshToken(
            "token-1", 1, Guid.NewGuid(), DateTime.UtcNow.AddDays(7));

        // Act
        var result = RefreshTokenReuseDetector.IsReuseDetected(token);

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void IsReuseDetected_RevokedTokenWithoutReplacement_ReturnsFalse()
    {
        // Arrange
        var token = new RefreshToken(
            "token-1", 1, Guid.NewGuid(), DateTime.UtcNow.AddDays(7));

        token.Revoke(DateTime.UtcNow);

        // Act
        var result = RefreshTokenReuseDetector.IsReuseDetected(token);

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void IsReuseDetected_RevokedTokenWithReplacement_ReturnsTrue()
    {
        // Arrange
        var token = new RefreshToken(
            "token-1", 1, Guid.NewGuid(), DateTime.UtcNow.AddDays(7));

        token.Revoke(DateTime.UtcNow, "token-2");

        // Act
        var result = RefreshTokenReuseDetector.IsReuseDetected(token);

        // Assert
        result.Should().BeTrue();
    }
}
