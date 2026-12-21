namespace Senswave.Presentation.Api.EndTests.Homes;

[Trait("Collection", "EnvironmentTests")]
public class HomeSharingTests(EnvironmentFixture fixture, ITestOutputHelper output) : EnvironmentTest(fixture, output)
{
    [Fact]
    public async Task Sharing_InviteAcceptListLeave()
    {
        // Arrange
        var homeId = await CreateHome();

        // Act: the owner invites the guest and the guest accepts
        await ShareHome(homeId, GuestSession, "Display");

        // Assert: the owner lists the guest and the guest reads the home
        Assert.NotNull(await FindSharing(homeId, GuestSession.Account.Email));
        using var guestRead = await Guest.GetAsync($"{Paths.HomesPath}/{homeId}");
        await Assert.Status(HttpStatusCode.OK, guestRead);

        // Act: the guest leaves
        using var leave = await Guest.DeleteAsync($"{Paths.HomesPath}/sharings/leave/{homeId}");

        // Assert: the API answers 400 for a home that the account cannot see
        await Assert.Status(HttpStatusCode.NoContent, leave);
        using var readAfterLeave = await Guest.GetAsync($"{Paths.HomesPath}/{homeId}");
        await Assert.Status(HttpStatusCode.BadRequest, readAfterLeave);
        Assert.Null(await FindSharing(homeId, GuestSession.Account.Email));
    }

    [Fact]
    public async Task Sharing_OwnerDeletesIt()
    {
        // Arrange
        var homeId = await CreateHome();
        var sharingId = await ShareHome(homeId, GuestSession, "Display");

        // Act
        using var delete = await Owner.DeleteAsync($"{Paths.HomesPath}/sharings/{sharingId}");

        // Assert
        await Assert.Status(HttpStatusCode.NoContent, delete);
        using var guestRead = await Guest.GetAsync($"{Paths.HomesPath}/{homeId}");
        await Assert.Status(HttpStatusCode.BadRequest, guestRead);
        Assert.Null(await FindSharing(homeId, GuestSession.Account.Email));
    }
}
