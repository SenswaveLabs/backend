using System.Threading.RateLimiting;

namespace Senswave.Api.RateLimiters;

public class RateLimitersOptions
{
    public const string Name = "RateLimiter";

    public bool Enabled { get; set; } = true;
    public string[] TrustedProxies { get; set; } = [];
    public string ClientAddressHeader { get; set; } = "CF-Connecting-IP";

    public TokenBucketRateLimiterOptions Module { get; set; } = new()
    {
        TokenLimit = 30,
        TokensPerPeriod = 1,
        ReplenishmentPeriod = TimeSpan.FromSeconds(1)
    };

    public TokenBucketRateLimiterOptions Auth { get; set; } = new()
    {
        TokenLimit = 5,
        TokensPerPeriod = 1,
        ReplenishmentPeriod = TimeSpan.FromSeconds(5)
    };

    public TokenBucketRateLimiterOptions Public { get; set; } = new()
    {
        TokenLimit = 10,
        TokensPerPeriod = 1,
        ReplenishmentPeriod = TimeSpan.FromSeconds(10)
    };
}
