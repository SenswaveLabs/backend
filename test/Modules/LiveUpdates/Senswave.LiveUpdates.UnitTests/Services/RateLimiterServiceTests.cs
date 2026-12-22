using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using Senswave.LiveUpdates.Api;
using Senswave.LiveUpdates.Api.Options;
using Senswave.LiveUpdates.Api.Services.RateLimiter;
using Microsoft.Extensions.Time.Testing;

namespace Senswave.LiveUpdates.UnitTests.Services;

[Trait("Collection", "UnitTests")]
public class RateLimiterServiceTests
{
    private const int Tokens = 5;
    private const int PeriodSeconds = 1;

    private readonly FakeTimeProvider _time = new();
    private readonly RateLimitingService _rateLimiterService;

    public RateLimiterServiceTests()
    {
        var loggerMock = new Mock<ILogger<RateLimitingService>>();
        var optionsMock = new Mock<IOptions<LiveUpdatesOptions>>();
        var options = new LiveUpdatesOptions
        {
            RateLimiter = new RateLimiterOptions
            {
                ReplenishmentPeriodSeconds = PeriodSeconds,
                TokensPerPeriod = Tokens
            }
        };

        optionsMock.Setup(o => o.Value).Returns(options);

        _rateLimiterService = new RateLimitingService(optionsMock.Object, _time, loggerMock.Object);
    }

    [Fact]
    public async Task InitialRequestWorks()
    {
        // Arrange
        var connectionId = "test-connection";

        // Act
        var result = await _rateLimiterService.RateLimitingAllowsToWork(connectionId);

        // Assert
        Assert.True(result.IsSuccess);
    }

    [Fact]
    public async Task LimitIsReached()
    {
        // Arrange
        var connectionId = "test-connection-2";

        // Act
        for (var i = 0; i < Tokens; i++)
        {
            var tmpRes = await _rateLimiterService.RateLimitingAllowsToWork(connectionId);

            if (tmpRes.IsFailure)
                Assert.Fail("Unexpected failure during initial requests.");
        }

        var result = await _rateLimiterService.RateLimitingAllowsToWork(connectionId);

        // Arrange
        Assert.False(result.IsSuccess);
    }

    [Fact]
    public async Task LimitIsResetAfterPeriod()
    {
        // Arrange
        var connectionId = "test-connection-3";

        // Act
        for (var i = 0; i < Tokens; i++)
        {
            await _rateLimiterService.RateLimitingAllowsToWork(connectionId);
        }

        _time.Advance(TimeSpan.FromSeconds(PeriodSeconds) + TimeSpan.FromTicks(1));

        var result = await _rateLimiterService.RateLimitingAllowsToWork(connectionId);

        // Assert
        Assert.True(result.IsSuccess);
    }

    [Fact]
    public async Task LimitStaysUntilThePeriodHasPassed()
    {
        // Arrange
        var connectionId = "test-connection-10";

        for (var i = 0; i < Tokens; i++)
        {
            await _rateLimiterService.RateLimitingAllowsToWork(connectionId);
        }

        // Act
        _time.Advance(TimeSpan.FromSeconds(PeriodSeconds));

        var result = await _rateLimiterService.RateLimitingAllowsToWork(connectionId);

        // Assert
        Assert.False(result.IsSuccess);
    }

    [Fact]
    public async Task MultipleConnectionsWorkIndependently()
    {
        // Arrange
        var connectionId1 = "test-connection-4";
        var connectionId2 = "test-connection-5";

        // Act
        for (var i = 0; i < Tokens - 2; i++)
        {
            var tmpRes = await _rateLimiterService.RateLimitingAllowsToWork(connectionId1);

            if (tmpRes.IsFailure)
                Assert.Fail("Unexpected failure during initial requests for connection 1.");

            var tmpRes2 = await _rateLimiterService.RateLimitingAllowsToWork(connectionId2);

            if (tmpRes2.IsFailure)
                Assert.Fail("Unexpected failure during initial requests for connection 2.");
        }

        var result1 = await _rateLimiterService.RateLimitingAllowsToWork(connectionId1);
        var result2 = await _rateLimiterService.RateLimitingAllowsToWork(connectionId2);

        // Assert
        Assert.True(result1.IsSuccess);
        Assert.True(result2.IsSuccess);
    }

    [Fact]
    public async Task ConcurrentlyWorksCorrectly()
    {
        // Arrange
        var connectionId = "test-connection-6";

        // Act
        for (var i = 0; i < Tokens; i++)
            _ = _rateLimiterService.RateLimitingAllowsToWork(connectionId);

        var result = await _rateLimiterService.RateLimitingAllowsToWork(connectionId);

        // Arrange
        Assert.False(result.IsSuccess);
    }

    [Fact]
    public async Task ConcurrentlyWorksCorrectlyForMultipleUsers()
    {
        // Arrange
        var connectionId = "test-connection-7";
        var connectionId2 = "test-connection-8";
        var connectionId3 = "test-connection-9";

        // Act
        for (var i = 0; i < Tokens; i++)
        {
            _ = _rateLimiterService.RateLimitingAllowsToWork(connectionId);
            _ = _rateLimiterService.RateLimitingAllowsToWork(connectionId2);
            _ = _rateLimiterService.RateLimitingAllowsToWork(connectionId3);
        }

        var result = await _rateLimiterService.RateLimitingAllowsToWork(connectionId);
        var result2 = await _rateLimiterService.RateLimitingAllowsToWork(connectionId2);
        var result3 = await _rateLimiterService.RateLimitingAllowsToWork(connectionId3);

        // Arrange
        Assert.False(result.IsSuccess);
        Assert.False(result2.IsSuccess);
        Assert.False(result3.IsSuccess);
    }
}
