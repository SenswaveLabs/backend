using Microsoft.AspNetCore.Http;
using Senswave.Infrastructure.Web.Exceptions;
using Serilog;
using Serilog.Events;
using Serilog.Extensions.Logging;

namespace Senswave.EndTests.Presentation.Logging;

[Trait("Collection", "UnitTests")]
public sealed class ExceptionLogTests
{
    [Fact]
    public async Task UnhandledException_IsLoggedWithItsStackTrace()
    {
        // Arrange
        var sink = new CollectingSink();
        await using var logger = new LoggerConfiguration().WriteTo.Sink(sink).CreateLogger();
        using var factory = new SerilogLoggerFactory(logger);
        var handler = new GlobalExceptionHandlerMiddleware(
            Microsoft.Extensions.Logging.LoggerFactoryExtensions.CreateLogger<GlobalExceptionHandlerMiddleware>(factory));
        var exception = new InvalidOperationException("Text.");

        // Act
        await handler.TryHandleAsync(new DefaultHttpContext(), exception, CancellationToken.None);

        // Assert
        var row = Assert.Single(sink.Events);
        Assert.Equal(LogEventLevel.Error, row.Level);
        Assert.Same(exception, row.Exception);
        Assert.Equal(
            nameof(InvalidOperationException),
            ((ScalarValue)row.Properties["ExceptionType"]).Value);
    }
}
