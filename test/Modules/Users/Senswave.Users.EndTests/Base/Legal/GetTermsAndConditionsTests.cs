using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.Users.Infrastructure.Services;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Senswave.Users.EndTests.Base.Legal;

[Trait("Collection", "EndTest")]
public class GetTermsAndConditionsTests(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    private const string CurrentVersion = "1.0.1";

    [Fact]
    public async Task AnyoneCanGetTermsAndConditions()
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        var version = LegalTestsHelpers.GetLatestVersion(LagalPpAndTcService.TermsAndConditionsDirPath);

        // Act
        await Task.Delay(200);
        var response = await client.GetAsync($"{Paths.LegalPath}/terms");
        var content = await response.Content.ReadAsStringAsync();
        var data = JsonSerializer.Deserialize<JsonObject>(content);

        // Assert
        Assert.True(response.IsSuccessStatusCode, $"Response code: {response.StatusCode}");
        Assert.Contains("# Terms and Conditions", content);
        Assert.NotNull(data);
        Assert.Equal(version, data["version"]!.ToString().Trim()); // dir - db
        Assert.Equal(CurrentVersion, data["version"]!.ToString().Trim()); // hardcoded - db
    }
}
