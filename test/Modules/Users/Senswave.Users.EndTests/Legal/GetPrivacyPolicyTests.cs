using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.Users.Infrastructure.Services;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Senswave.Users.EndTests.Legal;

[Trait("Collection", "EndTest")]
public class GetPrivacyPolicyTests(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task AnyoneCanGetPrivacyPolicy()
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        var version = LegalTestsHelpers.GetLatestVersion(LagalPpAndTcService.PrivacyPolicyDirPath);

        // Act
        await Task.Delay(200);
        var response = await client.GetAsync($"{Paths.LegalPath}/privacy");
        var content = await response.Content.ReadAsStringAsync();
        var data = JsonSerializer.Deserialize<JsonObject>(content);

        // Assert
        Assert.True(response.IsSuccessStatusCode, $"Response code: {response.StatusCode}");
        Assert.Contains("Privacy Policy", content);
        Assert.NotNull(data);
        Assert.Equal(version, data["version"]);
    }
}
