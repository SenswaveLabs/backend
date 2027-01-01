using MassTransit.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Senswave.Infrastructure.Diagnostics.Logging;
using Senswave.Integration.Homes.DetachDataSource;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using Serilog;

namespace Senswave.EndTests.Presentation.Logging;

[Trait("Collection", "EndTest")]
public sealed class RequestTrackingBusTests(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task MessageToAnotherModule_CarriesTheIdsOfTheRequest()
    {
        // Arrange
        var requestId = Guid.NewGuid().ToString();
        var brokerId = await PostBroker();
        var client = await AuthorizedUser();
        client.DefaultRequestHeaders.Add(RequestTracking.HeaderName, requestId);
        var harness = Services.GetRequiredService<ITestHarness>();

        // Act
        var response = await client.DeleteAsync($"{Paths.BrokersPath}/{brokerId}");

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(requestId, Assert.Single(response.Headers.GetValues(RequestTracking.HeaderName)));
        Assert.True(await harness.Consumed.Any<DetachDataSourceRequest>(x => x.Context.Message.DataSourceId == brokerId));

        var message = harness.Consumed.Select<DetachDataSourceRequest>(x => x.Context.Message.DataSourceId == brokerId).First();
        Assert.Equal(requestId, message.Context.Headers.Get<string>(RequestTracking.HeaderName));
        Assert.NotNull(message.Context.Headers.Get<string>("traceparent"));
        Assert.True(Guid.TryParse(message.Context.Headers.Get<string>(RequestTracking.UserHeaderName), out var userId));
        Assert.NotEqual(Guid.Empty, userId);
    }

    // ASP.NET Core creates the Activity that carries the request id only while its logger is enabled.
    [Fact]
    public void LoggerOfAHost_WorksAfterAnotherHostStops()
    {
        // Arrange
        var factory = Services.GetRequiredService<ILoggerFactory>();

        // Act
        Log.CloseAndFlush();

        // Assert
        Assert.True(factory.CreateLogger("Created after the other host").IsEnabled(LogLevel.Critical));
    }
}
