namespace Senswave.Presentation.Api.EndTests.Health;

[Trait("Collection", "EnvironmentTests")]
public class EnvironmentHealthTests(EnvironmentFixture fixture, ITestOutputHelper output) : EnvironmentTest(fixture, output)
{
    [Fact]
    public async Task Version_ReturnsTheRunningVersion()
    {
        // Act
        using var response = await Anonymous.GetAsync("api/version");

        // Assert
        await Assert.Status(HttpStatusCode.OK, response);
        Assert.False(string.IsNullOrWhiteSpace(await response.Content.ReadAsStringAsync()));
    }

    [Fact]
    public async Task Health_ReportsHealthy()
    {
        // Arrange
        if (Settings.HealthUrl is null)
        {
            Output.WriteLine("Skipped: SENSWAVE_HEALTH_URL is not set, so the health check has no address.");
            return;
        }

        // Act
        using var response = await Anonymous.GetAsync(Settings.HealthUrl);

        // Assert
        await Assert.Status(HttpStatusCode.OK, response);
        var body = await response.Content.ReadFromJsonAsync<JsonObject>();
        Assert.Equal("Healthy", body?["status"]?.GetValue<string>());
    }

    [Fact]
    public async Task WellKnownFiles_AreServed()
    {
        // Act
        using var assetLinks = await Anonymous.GetAsync(".well-known/assetlinks.json");
        using var appleAssociation = await Anonymous.GetAsync(".well-known/apple-app-site-association");

        // Assert
        await Assert.Status(HttpStatusCode.OK, assetLinks);
        await Assert.Status(HttpStatusCode.OK, appleAssociation);
    }
}
