using FluentAssertions;
using QuotesApi.Models;

namespace Quotes.Tests.Unit.Models;

public class ResultTests
{
    [Fact]
    public void Failure_ValueThrowsAndRetainsDomainError()
    {
        var error = new DomainError("Author", "Author is invalid.");
        var result = Result<string>.Failure(error);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().BeSameAs(error);
        var exception = Assert.Throws<InvalidOperationException>(
            () => _ = result.Value);
        exception.Message.Should().Be("A failed result has no value.");
    }
}
