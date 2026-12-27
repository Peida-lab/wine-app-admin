using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using System.Text.Json;
using WineApp.Api.Exceptions;

namespace WineApp.Test.Api.Exceptions;

public class GlobalExceptionHandlerTests
{
    private readonly GlobalExceptionHandler _handler = new(
        NullLogger<GlobalExceptionHandler>.Instance);

    [Fact]
    public async Task TryHandleAsync_UnexpectedException_ReturnsTrue()
    {
        // Arrange
        var context = CreateHttpContext();
        var exception = new Exception("Unexpected error");

        // Act
        var result = await _handler.TryHandleAsync(
            context, exception, CancellationToken.None);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public async Task TryHandleAsync_UnexpectedException_ReturnsInternalServerError()
    {
        // Arrange
        var context = CreateHttpContext();
        var exception = new Exception("Database connection failed");

        // Act
        await _handler.TryHandleAsync(
            context, exception, CancellationToken.None);

        // Assert
        Assert.Equal(
            StatusCodes.Status500InternalServerError,
            context.Response.StatusCode);
    }

    [Fact]
    public async Task TryHandleAsync_UnexpectedException_ReturnsProblemDetails()
    {
        // Arrange
        var context = CreateHttpContext();
        var exception = new Exception("Unexpected error");

        // Act
        await _handler.TryHandleAsync(
            context, exception, CancellationToken.None);

        context.Response.Body.Position = 0;

        var problemDetails =
            await JsonSerializer.DeserializeAsync<ProblemDetails>(
                context.Response.Body,
                new JsonSerializerOptions(JsonSerializerDefaults.Web));

        // Assert
        Assert.NotNull(problemDetails);
        Assert.Equal(500, problemDetails.Status);
        Assert.Equal("Ett oväntat fel inträffade.", problemDetails.Title);
        Assert.Equal("Något gick fel. Försök igen senare.", problemDetails.Detail);
        Assert.Equal("/api/wines", problemDetails.Instance);
        Assert.Equal("application/problem+json", context.Response.ContentType);
    }

    [Fact]
    public async Task TryHandleAsync_Exception_DoesNotExposeInternalErrorDetails()
    {
        // Arrange
        var context = CreateHttpContext();
        var exception = new Exception(
            "Database connection failed: sensitive information");

        // Act
        await _handler.TryHandleAsync(
            context, exception, CancellationToken.None);

        context.Response.Body.Position = 0;

        using var reader = new StreamReader(context.Response.Body);
        var responseBody = await reader.ReadToEndAsync();

        // Assert
        Assert.DoesNotContain("Database connection failed", responseBody);
        Assert.DoesNotContain("sensitive information", responseBody);
    }

    // TEST HELPERS

    private static DefaultHttpContext CreateHttpContext()
    {
        var context = new DefaultHttpContext();

        context.Request.Method = HttpMethods.Get;
        context.Request.Path = "/api/wines";
        context.Response.Body = new MemoryStream();

        return context;
    }
}