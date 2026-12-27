using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Senswave.Api.RateLimiters;
using Senswave.TestInfrastructure.TestEnvironments.Base;

namespace Senswave.EndTests.Presentation.RateLimiter;

[Trait("Collection", "EndTest")]
public class RateLimiterOffTests(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public void TestHost_HasRateLimiterOff()
    {
        // Act
        var options = Services.GetRequiredService<IOptions<RateLimitersOptions>>().Value;

        // Assert
        Assert.False(options.Enabled,
            "Keep the rate limiter off in ordinary test hosts. ASP.NET Core never disposes it, so it "
            + "keeps every finished host in memory and the tests run out of memory.");
    }
}
