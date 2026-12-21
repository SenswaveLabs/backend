namespace Senswave.Presentation.Api.EndTests.Users;

[Trait("Collection", "EnvironmentTests")]
[Trait("Requires", "Mailbox")]
public class RegistrationTests(EnvironmentFixture fixture, ITestOutputHelper output) : EnvironmentTest(fixture, output)
{
    [Fact]
    public async Task Register_Confirm_SignIn_DeleteAccount()
    {
        // Arrange
        Assert.True(Settings.MailboxUrl is not null,
            "This test needs SENSWAVE_MAILBOX_URL. Exclude it with the filter Requires!=Mailbox.");
        var account = new TestAccount($"{Settings.RunPrefix}{Guid.NewGuid():N}@senswave.test", "E2e-Temp-123456!");

        // Act
        await Fixture.RegisterAndConfirm(account);
        using var session = await ApiSession.TrySignIn(Settings, account);

        // Assert
        Assert.NotNull(session);
        using var user = await session.Client.GetAsync(Paths.UsersPath);
        await Assert.Status(HttpStatusCode.OK, user);

        // Act: delete the account
        using var delete = await session.Client.DeleteAsync($"{Paths.UsersPath}/account");

        // Assert
        await Assert.Status(HttpStatusCode.NoContent, delete);
        Assert.Null(await ApiSession.TrySignIn(Settings, account));
    }
}
