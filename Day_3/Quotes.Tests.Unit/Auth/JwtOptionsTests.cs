
using FluentAssertions;
using QuotesApi.Auth;
using System.ComponentModel.DataAnnotations;

namespace Quotes.Tests.Unit.Auth;

public class JwtOptionsTests
{
    [Fact]
    public void Validate_ValidOptions_ReturnsNoErrors()
    {
        // Arrange
        var options = new JwtOptions
        {
            Issuer = "QuotesApi",
            Audience = "QuotesUsers",
            Key = new string('A', 32),
            AccessTokenMinutes = 15
        };

        // Act
        var results = options.Validate(
            new ValidationContext(options)).ToList();

        // Assert
        results.Should().BeEmpty();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(1441)]
    public void DataAnnotations_InvalidAccessTokenMinutes_FailsValidation(int minutes)
    {
        // Arrange
        var options = new JwtOptions
        {
            Issuer = "QuotesApi",
            Audience = "QuotesUsers",
            Key = new string('A', 32),
            AccessTokenMinutes = minutes
        };

        // Act
        Action act = () => Validator.ValidateObject(
            options,
            new ValidationContext(options),
            validateAllProperties: true);

        // Assert
        act.Should().Throw<ValidationException>();
    }

    [Fact]
    public void Validate_ShortSigningKey_ReturnsKeyError()
    {
        // Arrange
        var options = new JwtOptions
        {
            Issuer = "QuotesApi",
            Audience = "QuotesUsers",
            Key = "short-key",
            AccessTokenMinutes = 15
        };

        // Act
        var results = options.Validate(
            new ValidationContext(options)).ToList();

        // Assert
        results.Should().ContainSingle();
        results[0].MemberNames.Should().Contain(nameof(JwtOptions.Key));
    }

    [Fact]
    public void Validate_Exactly32ByteKey_ReturnsNoErrors()
    {
        // Arrange
        var options = new JwtOptions
        {
            Issuer = "QuotesApi",
            Audience = "QuotesUsers",
            Key = new string('A', 32),
            AccessTokenMinutes = 15
        };

        // Act
        var results = options.Validate(
            new ValidationContext(options)).ToList();

        // Assert
        results.Should().BeEmpty();
    }


    [Theory]
    [InlineData("", "QuotesUsers", "AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA")]
    [InlineData("QuotesApi", "", "AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA")]
    [InlineData("QuotesApi", "QuotesUsers", "")]
    public void Validate_MissingRequiredFields_ThrowsValidationException(
        string issuer,
        string audience,
        string key)
    {
        // Arrange
        var options = new JwtOptions
        {
            Issuer = issuer,
            Audience = audience,
            Key = key,
            AccessTokenMinutes = 15
        };

        // Act
        Action act = () => Validator.ValidateObject(
            options,
            new ValidationContext(options),
            validateAllProperties: true);

        // Assert
        act.Should().Throw<ValidationException>();
    }

}
