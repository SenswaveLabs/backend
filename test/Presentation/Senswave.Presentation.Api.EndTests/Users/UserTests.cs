namespace Senswave.Presentation.Api.EndTests.Users;

[Trait("Collection", "EnvironmentTests")]
public class UserTests(EnvironmentFixture fixture, ITestOutputHelper output) : EnvironmentTest(fixture, output)
{
    [Fact]
    public async Task GetUser_ReturnsTheSignedInAccount()
    {
        // Act
        using var response = await Owner.GetAsync(Paths.UsersPath);

        // Assert
        var user = await Assert.StatusAndBody<JsonObject>(HttpStatusCode.OK, response);
        Assert.Equal(OwnerSession.Account.Email, user["email"]?.GetValue<string>(), ignoreCase: true);
    }

    [Fact]
    public async Task UpdateSettings_ChangesAndRestoresASetting()
    {
        // Arrange
        using var before = await Owner.GetAsync(Paths.UsersPath);
        var original = await Assert.StatusAndBody<JsonObject>(HttpStatusCode.OK, before);
        var originalTheme = original["theme"]!.GetValue<string>();
        var originalLanguage = original["language"]!.GetValue<string>();
        var newTheme = string.Equals(originalTheme, "dark", StringComparison.OrdinalIgnoreCase) ? "light" : "dark";

        // The restore is registered before the change, so a failure in the middle still restores it.
        Tracker.Add("restore user settings", async () =>
        {
            using var restore = await Owner.PatchAsync(
                $"{Paths.UsersPath}/settings",
                Json(new JsonObject { ["theme"] = originalTheme, ["language"] = originalLanguage }));
            await Assert.Status(HttpStatusCode.NoContent, restore);
        });

        // Act
        using var patch = await Owner.PatchAsync(
            $"{Paths.UsersPath}/settings",
            Json(new JsonObject { ["theme"] = newTheme }));

        // Assert
        await Assert.Status(HttpStatusCode.NoContent, patch);
        using var after = await Owner.GetAsync(Paths.UsersPath);
        var changed = await Assert.StatusAndBody<JsonObject>(HttpStatusCode.OK, after);
        Assert.Equal(newTheme, changed["theme"]?.GetValue<string>(), ignoreCase: true);
    }
}
