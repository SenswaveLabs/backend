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
        await AssertStatus(HttpStatusCode.OK, response);
        var terms = await Read<JsonObject>(response);
        Assert.False(string.IsNullOrWhiteSpace(terms["content"]?.GetValue<string>()));
    }

    [Fact]
    public async Task PrivacyPolicy_HasContent()
    {
        // Act
        using var response = await Anonymous.GetAsync($"{Paths.LegalPath}/privacy");

        // Assert
        await AssertStatus(HttpStatusCode.OK, response);
        var policy = await Read<JsonObject>(response);
        Assert.False(string.IsNullOrWhiteSpace(policy["content"]?.GetValue<string>()));
    }
}
