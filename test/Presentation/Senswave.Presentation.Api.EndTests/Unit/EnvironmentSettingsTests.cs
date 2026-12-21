namespace Senswave.Presentation.Api.EndTests.Unit;

[Trait("Collection", "UnitTests")]
public class EnvironmentSettingsTests
{
    private static Dictionary<string, string> Complete() => new()
    {
        ["SENSWAVE_API_URL"] = "http://localhost:7070",
        ["SENSWAVE_OWNER_EMAIL"] = "owner@senswave.test",
        ["SENSWAVE_OWNER_PASSWORD"] = "p1",
        ["SENSWAVE_GUEST_EMAIL"] = "guest@senswave.test",
        ["SENSWAVE_GUEST_PASSWORD"] = "p2",
        ["SENSWAVE_INTRUDER_EMAIL"] = "intruder@senswave.test",
        ["SENSWAVE_INTRUDER_PASSWORD"] = "p3",
    };

    [Fact]
    public void From_UsesDefaults_ForOptionalValues()
    {
        // Act
        var settings = EnvironmentSettings.From(Complete());

        // Assert
        Assert.Equal("e2e-run-", settings.RunPrefix);
        Assert.Equal("e2e-upgrade-", settings.UpgradePrefix);
        Assert.Null(settings.MailboxUrl);
        Assert.Null(settings.HealthUrl);
        Assert.EndsWith("/", settings.ApiUrl.AbsoluteUri);
    }

    [Fact]
    public void From_NamesEveryMissingVariable()
    {
        // Arrange
        var values = Complete();
        values.Remove("SENSWAVE_API_URL");
        values["SENSWAVE_GUEST_PASSWORD"] = " ";

        // Act
        var error = Assert.Throws<InvalidOperationException>(() => EnvironmentSettings.From(values));

        // Assert
        Assert.Contains("SENSWAVE_API_URL", error.Message);
        Assert.Contains("SENSWAVE_GUEST_PASSWORD", error.Message);
    }

    [Theory]
    [InlineData("SENSWAVE_RUN_PREFIX", "h-")]
    [InlineData("SENSWAVE_RUN_PREFIX", "e2e-run")]
    [InlineData("SENSWAVE_UPGRADE_PREFIX", "up")]
    [InlineData("SENSWAVE_UPGRADE_PREFIX", "e2e-upgrade")]
    public void From_RejectsPrefixesThatAreTooShortOrHaveNoTrailingDash(string name, string prefix)
    {
        // Arrange
        var values = Complete();
        values[name] = prefix;

        // Act
        var error = Assert.Throws<InvalidOperationException>(() => EnvironmentSettings.From(values));

        // Assert
        Assert.Contains(name, error.Message);
    }

    [Fact]
    public void From_RejectsEqualOrNestedPrefixes()
    {
        // Arrange
        var values = Complete();
        values["SENSWAVE_RUN_PREFIX"] = "e2e-";
        values["SENSWAVE_UPGRADE_PREFIX"] = "e2e-upgrade-";

        // Act and assert
        Assert.Throws<InvalidOperationException>(() => EnvironmentSettings.From(values));
    }
}
