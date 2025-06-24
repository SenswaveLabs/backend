using Senswave.TestInfrastructure.TestEnvironments.Limit;

namespace Senswave.Presentation.Api.EndTests.Health;


// TODO: TO limits collection
[Collection("Base E2E Tests Collection")]
[Trait("Collection", "EndTest")]
public class HealthTest(LimitTestEnvironment factory) : LimitFeatureTest(factory)
{
    [Fact]
    public async Task ServiceHealthyWithRateLimiting()
    {
        // Arrange
        var path = "/api/health";
        var client = CreateClient();

        // Act
        var validResult = await client.GetAsync(path);

        for (int i = 0; i < 499; i++)
            await client.GetAsync(path);
        
        var result = await client.GetAsync(path);

        // Assert
        Assert.True(validResult.IsSuccessStatusCode);
        Assert.Equal(HttpStatusCode.OK, validResult.StatusCode);
        Assert.Equal(HttpStatusCode.TooManyRequests, result.StatusCode);
    }
}
