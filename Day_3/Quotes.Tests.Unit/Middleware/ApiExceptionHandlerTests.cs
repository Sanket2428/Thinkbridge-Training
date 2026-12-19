using System.Text.Json;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;
using QuotesApi.Middleware;

namespace Quotes.Tests.Unit.Middleware;

public class ApiExceptionHandlerTests
{
    [Fact]
    public async Task TryHandleAsync_ArgumentException_ReturnsBadRequestDetails()
    {
        var response = await HandleAsync(new ArgumentException("Invalid input."));

        response.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
        response.ContentType.Should().Be("application/problem+json");
        using var problem = JsonDocument.Parse(response.Body);
        problem.RootElement.GetProperty("title").GetString()
            .Should().Be("Invalid collection operation.");
        problem.RootElement.GetProperty("detail").GetString()
            .Should().Be("Invalid input.");
    }

    [Fact]
    public async Task TryHandleAsync_InvalidOperationException_ReturnsBadRequestDetails()
    {
        var response = await HandleAsync(
            new InvalidOperationException("Collection operation is invalid."));

        response.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
        using var problem = JsonDocument.Parse(response.Body);
        problem.RootElement.GetProperty("detail").GetString()
            .Should().Be("Collection operation is invalid.");
    }

    [Fact]
    public async Task TryHandleAsync_UnexpectedException_HidesInternalDetails()
    {
        var response = await HandleAsync(
            new Exception("Database connection string must not be exposed."));

        response.StatusCode.Should().Be(StatusCodes.Status500InternalServerError);
        response.ContentType.Should().Be("application/problem+json");
        using var problem = JsonDocument.Parse(response.Body);
        problem.RootElement.GetProperty("title").GetString()
            .Should().Be("An unexpected error occurred.");
        problem.RootElement.GetProperty("detail").GetString()
            .Should().Be("An internal server error occurred.");
        response.Body.Should().NotContain("Database connection string");
    }

    private static async Task<(int StatusCode, string? ContentType, string Body)>
        HandleAsync(Exception exception)
    {
        var context = new DefaultHttpContext();
        using var output = new MemoryStream();
        context.Response.Body = output;

        var handled = await new ApiExceptionHandler(
                NullLogger<ApiExceptionHandler>.Instance)
            .TryHandleAsync(context, exception, CancellationToken.None);

        handled.Should().BeTrue();
        output.Position = 0;
        using var reader = new StreamReader(output, leaveOpen: true);
        var body = await reader.ReadToEndAsync();

        return (
            context.Response.StatusCode,
            context.Response.ContentType,
            body);
    }
}
