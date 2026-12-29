using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;
using Senswave.Infrastructure.Diagnostics.Logging;
using Senswave.Infrastructure.Web.Diagnostics;
using Serilog;
using Serilog.Events;
using System.Diagnostics;

namespace Senswave.EndTests.Presentation.Logging;

[Trait("Collection", "UnitTests")]
public sealed class DiagnosticsMiddlewareTests
{
    private const string TraceIdentifier = "0HNABC:00000001";

    [Theory]
    [InlineData("Abc-1_2.3:4")]
    [InlineData("aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa")]
    public async Task ValidHeader_BecomesRequestId(string header)
    {
        // Act
        var requestId = await GetRequestId(header);

        // Assert
        Assert.Equal(header, requestId);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("a] [UserId: 1")]
    [InlineData("abc]")]
    [InlineData("aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa")]
    public async Task MissingOrInvalidHeader_FallsBackToTraceIdentifier(string? header)
    {
        // Act
        var requestId = await GetRequestId(header);

        // Assert
        Assert.Equal(TraceIdentifier, requestId);
    }

    [Fact]
    public async Task Path_IsKeptDuringTheWholeRequest()
    {
        // Arrange
        var sink = new CollectingSink();
        await using var logger = new LoggerConfiguration().Enrich.FromLogContext().WriteTo.Sink(sink).CreateLogger();
        var context = new DefaultHttpContext();
        context.Request.Path = "/homes";

        // Act
        await CreateMiddleware().InvokeAsync(context, async _ =>
        {
            await Task.Yield();
            logger.Information("Text.");
        });

        // Assert
        var path = (ScalarValue)Assert.Single(sink.Events).Properties["Path"];
        Assert.Equal("/homes", path.Value?.ToString());
    }

    private static async Task<string?> GetRequestId(string? header)
    {
        using var activity = new Activity("test").Start();
        var context = new DefaultHttpContext { TraceIdentifier = TraceIdentifier };

        if (header is not null)
            context.Request.Headers[RequestTracking.HeaderName] = header;

        string? requestId = null;

        await CreateMiddleware().InvokeAsync(context, _ =>
        {
            requestId = Activity.Current?.GetBaggageItem(RequestTracking.BaggageName);
            return Task.CompletedTask;
        });

        return requestId;
    }

    private static DiagnosticsMiddleware CreateMiddleware() => new(NullLogger<DiagnosticsMiddleware>.Instance);
}
