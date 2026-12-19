
using FluentAssertions;
using QuotesApi.Models;

namespace Quotes.Tests.Unit.Models;

public class QuoteTests
{
    [Fact]
    public void Create_ValidInputs_ReturnsSuccessfulQuote()
    {
        // Arrange
        const string author = "John";
        const string text = "Believe in yourself.";

        // Act
        var result = Quote.Create(author, text, 1, DateTimeOffset.UnixEpoch);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Author.Should().Be(author);
        result.Value.Text.Should().Be(text);
        result.Value.OwnerId.Should().Be(1);
    }

    [Fact]
    public void Create_AuthorWithExtraWhitespace_NormalizesWhitespace()
    {
        // Arrange
        const string author = "  John   Smith  ";

        // Act
        var result = Quote.Create(author, "Sample quote", 1, DateTimeOffset.UnixEpoch);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Author.Should().Be("John Smith");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_InvalidAuthor_ReturnsAuthorError(string? author)
    {
        // Arrange
        const string text = "Valid quote";

        // Act
        var result = Quote.Create(author, text, 1, DateTimeOffset.UnixEpoch);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error!.Field.Should().Be("Author");
    }

    [Fact]
    public void Create_AuthorExceedsMaximumLength_ReturnsFailure()
    {
        // Arrange
        var author = new string('A', Quote.MaxAuthorLength + 1);

        // Act
        var result = Quote.Create(author, "Valid quote", 1, DateTimeOffset.UnixEpoch);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error!.Field.Should().Be("Author");
    }

    [Theory]
    [InlineData("...")]
    [InlineData("!!!")]
    [InlineData("***")]
    public void Create_AuthorWithoutLettersOrDigits_ReturnsFailure(string author)
    {
        // Arrange
        const string text = "Valid quote";

        // Act
        var result = Quote.Create(author, text, 1, DateTimeOffset.UnixEpoch);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error!.Message.Should().Contain("letter or digit");
    }

    [Fact]
    public void Create_NullText_ReturnsTextError()
    {
        // Arrange
        const string author = "John";

        // Act
        var result = Quote.Create(author, null, 1, DateTimeOffset.UnixEpoch);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error!.Field.Should().Be("Text");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_EmptyText_ReturnsFailure(string text)
    {
        // Arrange
        // Act
        var result = Quote.Create("John", text, 1, DateTimeOffset.UnixEpoch);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error!.Field.Should().Be("Text");
    }

    [Fact]
    public void Create_TextExceedsMaximumLength_ReturnsFailure()
    {
        // Arrange
        var text = new string('A', Quote.MaxTextLength + 1);

        // Act
        var result = Quote.Create("John", text, 1, DateTimeOffset.UnixEpoch);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error!.Field.Should().Be("Text");
    }

    [Theory]
    [InlineData("...")]
    [InlineData("!!!")]
    public void Create_TextWithoutLettersOrDigits_ReturnsFailure(string text)
    {
        // Arrange
        // Act
        var result = Quote.Create("John", text, 1, DateTimeOffset.UnixEpoch);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error!.Message.Should().Contain("letter or digit");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Create_InvalidOwnerId_ReturnsFailure(int ownerId)
    {
        // Arrange
        const string author = "John";
        const string text = "Valid quote";

        // Act
        var result = Quote.Create(author, text, ownerId, DateTimeOffset.UnixEpoch);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error!.Field.Should().Be("OwnerId");
    }

    [Fact]
    public void Create_TextWithAllowedLineBreaks_ReturnsSuccess()
    {
        // Arrange
        const string text = "First line\nSecond line";

        // Act
        var result = Quote.Create("John", text, 1, DateTimeOffset.UnixEpoch);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Text.Should().Be(text);
    }

    [Fact]
    public void ChangeAuthor_ValidAuthor_UpdatesAuthor()
    {
        // Arrange
        var quote = Quote.Create("John", "Sample quote", 1, DateTimeOffset.UnixEpoch).Value;

        // Act
        var result = quote.ChangeAuthor("David", DateTimeOffset.UnixEpoch);

        // Assert
        result.IsSuccess.Should().BeTrue();
        quote.Author.Should().Be("David");
    }

    [Fact]
    public void ChangeAuthor_InvalidAuthor_DoesNotUpdateAuthor()
    {
        // Arrange
        var quote = Quote.Create("John", "Sample quote", 1, DateTimeOffset.UnixEpoch).Value;

        // Act
        var result = quote.ChangeAuthor("!!!", DateTimeOffset.UnixEpoch);

        // Assert
        result.IsSuccess.Should().BeFalse();
        quote.Author.Should().Be("John");
    }

    [Fact]
    public void Delete_ValidQuote_MarksQuoteAsDeleted()
    {
        // Arrange
        var quote = Quote.Create("John", "Sample quote", 1, DateTimeOffset.UnixEpoch).Value;

        // Act
        quote.Delete(DateTimeOffset.UnixEpoch);

        // Assert
        quote.IsDeleted.Should().BeTrue();
    }


    [Theory]
    [InlineData("\u0001John")]
    [InlineData("John\u0000")]
    public void Create_AuthorWithControlCharacters_ReturnsFailure(string author)
    {
        // Arrange
        const string text = "Valid quote";

        // Act
        var result = Quote.Create(author, text, 1, DateTimeOffset.UnixEpoch);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error!.Field.Should().Be("Author");
    }

    [Theory]
    [InlineData("First\u0001Second")]
    [InlineData("First\u0000Second")]
    public void Create_TextWithDisallowedControlCharacters_ReturnsFailure(string text)
    {
        // Arrange
        // Act
        var result = Quote.Create("John", text, 1, DateTimeOffset.UnixEpoch);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error!.Field.Should().Be("Text");
    }

    [Theory]
    [InlineData("First\tSecond")]
    [InlineData("First\rSecond")]
    [InlineData("First\nSecond")]
    public void Create_TextWithAllowedControlCharacters_ReturnsSuccess(string text)
    {
        // Arrange
        // Act
        var result = Quote.Create("John", text, 1, DateTimeOffset.UnixEpoch);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Text.Should().Be(text);
    }

    [Fact]
    public void ChangeAuthor_ControlCharacter_ReturnsFailure()
    {
        // Arrange
        var quote = Quote.Create("John", "Sample quote", 1, DateTimeOffset.UnixEpoch).Value;

        // Act
        var result = quote.ChangeAuthor("John\u0001", DateTimeOffset.UnixEpoch);

        // Assert
        result.IsSuccess.Should().BeFalse();
        quote.Author.Should().Be("John");
    }

}
