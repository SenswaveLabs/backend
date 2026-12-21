using Senswave.TestInfrastructure.TestSetup.Models.Common;

namespace Senswave.Presentation.Api.EndTests.Users;

[Trait("Collection", "EnvironmentTests")]
public class AuthTests(EnvironmentFixture fixture, ITestOutputHelper output) : EnvironmentTest(fixture, output)
{
    [Fact]
    public async Task Login_ReturnsTokens()
    {
        // Arrange
        var account = Settings.Intruder;

        // Act
        using var response = await Anonymous.PostAsync(
            $"{Paths.AuthPath}/login",
            Json(new JsonObject { ["email"] = account.Email, ["password"] = account.Password }));

        // Assert
        await AssertStatus(HttpStatusCode.OK, response);
        var tokens = await Read<AuthResponse>(response);
        Assert.False(string.IsNullOrEmpty(tokens.AccessToken));
        Assert.False(string.IsNullOrEmpty(tokens.RefreshToken));
    }

    [Fact]
    public async Task Refresh_ReturnsANewAccessToken()
    {
        // Arrange
        // A new session, so the shared sessions of the fixture keep valid tokens.
        using var session = await ApiSession.TrySignIn(Settings, Settings.Intruder);
        Assert.NotNull(session);
        var firstRefreshToken = session.RefreshToken;

        // Act
        await session.Refresh();
        using var response = await session.Client.GetAsync(Paths.UsersPath);

        // Assert
        await AssertStatus(HttpStatusCode.OK, response);
        Assert.NotEqual(firstRefreshToken, session.RefreshToken);
    }

    [Fact]
    public async Task ProtectedEndpoint_Returns401_WithoutAToken()
    {
        // Act
        using var response = await Anonymous.GetAsync(Paths.HomesPath);

        // Assert
        await AssertStatus(HttpStatusCode.Unauthorized, response);
    }
}
