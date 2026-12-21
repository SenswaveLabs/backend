namespace Senswave.Presentation.Api.EndTests.Automations;

/// <summary>
/// What a guest of each home sharing type and a stranger can do with an automation. An automation
/// follows the sharing of its home, not the sharing of a device. The API answers 400, not 404, to a
/// stranger who reads, renames, switches or deletes an automation and 404 to a stranger who lists
/// the automations of the home, as the end-to-end tests of the Automations module assert. The guest
/// never creates an automation: it would belong to another account than the home.
/// </summary>
[Trait("Collection", "EnvironmentTests")]
public class AutomationAccessTests(EnvironmentFixture fixture, ITestOutputHelper output) : EnvironmentTest(fixture, output)
{
    // One home and one automation serve the three accounts. The home sharing changes from Display to
    // Manage; the API has no update, so the owner deletes the sharing and shares again.
    [Fact]
    public async Task AccessFollowsTheHomeSharing()
    {
        // Arrange
        var home = await CreateDeviceHome();
        var deviceId = await CreateDevice(home);
        var sourceId = await CreateBooleanOperation(deviceId);
        var targetId = await CreateBooleanOperation(deviceId);
        var automationId = await CreateAutomation(
            home.HomeId,
            [sourceId],
            [],
            [OperationResult(targetId, true)]);

        var automation = $"{Paths.AutomationPath}/{automationId}";
        var display = $"{Paths.AutomationPath}/display?homeId={home.HomeId}";
        var originalName = (await ReadAutomation(automationId))["name"]?.GetValue<string>();

        // Act: a stranger
        using var intruderDisplay = await Intruder.GetAsync(display);
        using var intruderRead = await Intruder.GetAsync(automation);
        using var intruderRename = await Intruder.PatchAsync(automation, Rename());
        using var intruderState = await Intruder.PutAsync($"{automation}/state", Json(new JsonObject { ["isEnabled"] = false }));
        using var intruderDelete = await Intruder.DeleteAsync(automation);

        // Assert: the display answers 404, the other calls 400
        await Assert.Status(HttpStatusCode.NotFound, intruderDisplay);
        await Assert.Status(HttpStatusCode.BadRequest, intruderRead);
        await Assert.Status(HttpStatusCode.BadRequest, intruderRename);
        await Assert.Status(HttpStatusCode.BadRequest, intruderState);
        await Assert.Status(HttpStatusCode.BadRequest, intruderDelete);

        // Act: a guest with the home sharing Display
        var sharingId = await ShareHome(home.HomeId, Fixture.Guest, "Display");
        using var displayList = await Guest.GetAsync(display);
        using var displayRead = await Guest.GetAsync(automation);
        using var displayRename = await Guest.PatchAsync(automation, Rename());

        // Assert: the guest sees the automation but changes nothing
        var listed = await Assert.StatusAndBody<JsonObject>(HttpStatusCode.OK, displayList);
        Assert.Contains(
            listed["items"]!.AsArray().OfType<JsonObject>(),
            item => item["id"]?.GetValue<Guid>() == automationId);
        await Assert.Status(HttpStatusCode.OK, displayRead);
        await Assert.Status(HttpStatusCode.BadRequest, displayRename);
        Assert.Equal(originalName, (await ReadAutomation(automationId))["name"]?.GetValue<string>());

        // Act: the same guest with the home sharing Manage
        using var unshare = await Owner.DeleteAsync($"{Paths.HomesPath}/sharings/{sharingId}");
        await Assert.Status(HttpStatusCode.NoContent, unshare);
        await ShareHome(home.HomeId, Fixture.Guest, "Manage");
        var manageName = NewName("automation");
        using var manageRename = await Guest.PatchAsync(automation, Rename(manageName));
        using var manageState = await Guest.PutAsync($"{automation}/state", Json(new JsonObject { ["isEnabled"] = false }));

        // Assert
        await Assert.Status(HttpStatusCode.NoContent, manageRename);
        await Assert.Status(HttpStatusCode.NoContent, manageState);

        // Assert: the automation is still there, with the changes of the Manage guest only
        var after = await ReadAutomation(automationId);
        Assert.Equal(manageName, after["name"]?.GetValue<string>());
        Assert.False(after["isEnabled"]?.GetValue<bool>());
    }

    private HttpContent Rename(string? name = null) => Json(new JsonObject { ["name"] = name ?? NewName("automation") });
}
