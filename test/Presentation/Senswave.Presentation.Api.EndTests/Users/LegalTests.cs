namespace Senswave.Presentation.Api.EndTests.Users;

[Trait("Collection", "EnvironmentTests")]
public class LegalTests(EnvironmentFixture fixture, ITestOutputHelper output) : EnvironmentTest(fixture, output)
{
    [Fact]
    public async Task Terms_HaveContent()
    {
        // Act
        using var response = await Anonymous.GetAsync($"{Paths.LegalPath}/terms");

        // Assert
        var terms = await Assert.StatusAndBody<JsonObject>(HttpStatusCode.OK, response);
        Assert.False(string.IsNullOrWhiteSpace(terms["content"]?.GetValue<string>()));
    }

    [Fact]
    public async Task PrivacyPolicy_HasContent()
    {
        // Act
        using var response = await Anonymous.GetAsync($"{Paths.LegalPath}/privacy");

        // Assert
        var policy = await Assert.StatusAndBody<JsonObject>(HttpStatusCode.OK, response);
        Assert.False(string.IsNullOrWhiteSpace(policy["content"]?.GetValue<string>()));
    }
}
