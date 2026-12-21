namespace Senswave.Presentation.Api.EndTests.Devices;

/// <summary>
/// A device sharing replaces, for one device, the access that a home sharing gives. The list of
/// sharings of a device shows every account the home is shared with: without a device sharing the
/// item has no <c>sharingId</c> and the type that follows from the home (<c>Display</c> on the home
/// is <c>Action</c> on its devices).
/// </summary>
[Trait("Collection", "EnvironmentTests")]
public class DeviceSharingTests(EnvironmentFixture fixture, ITestOutputHelper output) : EnvironmentTest(fixture, output)
{
    [Fact]
    public async Task DeviceSharing_SetListDelete()
    {
        // Arrange: the API shares a device only with an account that the home is shared with
        var home = await CreateDeviceHome();
        var deviceId = await CreateDevice(home);
        await ShareHome(home.HomeId, GuestSession, "Display");

        var fromHome = await FindGuest(deviceId);
        Assert.Equal("Action", fromHome["sharingType"]?.GetValue<string>());
        Assert.Null(fromHome["sharingId"]?.GetValue<Guid?>());

        // Act: set
        await ShareDevice(deviceId, GuestSession, "Manage");

        // Assert: the list shows the device sharing
        var shared = await FindGuest(deviceId);
        Assert.Equal("Manage", shared["sharingType"]?.GetValue<string>());
        var sharingId = shared["sharingId"]?.GetValue<Guid?>();
        Assert.True(sharingId is not null && sharingId != Guid.Empty, $"The device sharing of {GuestSession.Account.Email} has no id.");

        // Act: delete
        using var delete = await Owner.DeleteAsync($"{Paths.DevicesPath}/sharings/{sharingId}");

        // Assert: the guest has the access of the home again, and the sharing is gone
        await Assert.Status(HttpStatusCode.NoContent, delete);

        var afterDelete = await FindGuest(deviceId);
        Assert.Equal("Action", afterDelete["sharingType"]?.GetValue<string>());
        Assert.Null(afterDelete["sharingId"]?.GetValue<Guid?>());

        using var deleteAgain = await Owner.DeleteAsync($"{Paths.DevicesPath}/sharings/{sharingId}");
        await Assert.Status(HttpStatusCode.NotFound, deleteAgain);
    }

    private async Task<JsonObject> FindGuest(Guid deviceId)
    {
        using var response = await Owner.GetAsync($"{Paths.DevicesPath}/sharings?deviceId={deviceId}");
        var answer = await Assert.StatusAndBody<JsonObject>(HttpStatusCode.OK, response);
        var items = answer["items"]!.AsArray().OfType<JsonObject>().ToList();
        var guest = Assert.Single(items);
        Assert.Equal(GuestSession.Account.Email, guest["friendEmail"]?.GetValue<string>(), StringComparer.OrdinalIgnoreCase);
        return guest;
    }
}
