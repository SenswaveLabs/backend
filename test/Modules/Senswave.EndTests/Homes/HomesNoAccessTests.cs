using System.Text.Json.Nodes;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestSetup.Models;
using Senswave.TestInfrastructure.TestSetup.Models.Homes;

namespace Senswave.EndTests.Homes;

[Trait("Collection", "EndTest")]
public class HomesNoAccessTests(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Theory]
    [InlineData("GET", "")]
    [InlineData("PATCH", "")]
    [InlineData("DELETE", "")]
    [InlineData("PUT", "/datasource")]
    [InlineData("DELETE", "/datasource")]
    [InlineData("POST", "/rooms")]
    [InlineData("GET", "/rooms/display")]
    [InlineData("GET", "/rooms/{roomId}")]
    [InlineData("PATCH", "/rooms/{roomId}")]
    [InlineData("DELETE", "/rooms/{roomId}")]
    public async Task StrangerGetsTheSameAnswerAsForAMissingHome(string method, string path)
    {
        // Arrange
        var stranger = await CreateIntruder();
        var homeId = await PostHome();
        var roomId = await PostRoom(homeId);
        path = path.Replace("{roomId}", roomId.ToString());

        // Act
        var foreign = await Send(stranger, method, $"{Paths.HomesPath}/{homeId}{path}", Body(method, path));
        var missing = await Send(stranger, method, $"{Paths.HomesPath}/{Guid.NewGuid()}{path}", Body(method, path));

        // Assert
        await NoAccessAssertions.AssertSameNotFound(missing, foreign);
    }

    [Fact]
    public async Task StrangerGetsTheSameAnswerAsForAMissingHomeOnSharings()
    {
        // Arrange
        var stranger = await CreateIntruder();
        var homeId = await PostHome();
        var missingId = Guid.NewGuid();

        // Act
        var foreignList = await stranger.GetAsync($"{Paths.HomesPath}/sharings?homeId={homeId}");
        var missingList = await stranger.GetAsync($"{Paths.HomesPath}/sharings?homeId={missingId}");
        var foreignInvite = await stranger.PostAsync($"{Paths.HomesPath}/sharings", Invitation(homeId));
        var missingInvite = await stranger.PostAsync($"{Paths.HomesPath}/sharings", Invitation(missingId));
        var foreignLeave = await stranger.DeleteAsync($"{Paths.HomesPath}/sharings/leave/{homeId}");
        var missingLeave = await stranger.DeleteAsync($"{Paths.HomesPath}/sharings/leave/{missingId}");

        // Assert
        await NoAccessAssertions.AssertSameNotFound(missingList, foreignList);
        await NoAccessAssertions.AssertSameNotFound(missingInvite, foreignInvite);
        await NoAccessAssertions.AssertSameNotFound(missingLeave, foreignLeave);
    }

    [Fact]
    public async Task StrangerGetsTheSameAnswerAsForAMissingSharing()
    {
        // Arrange
        var stranger = await CreateIntruder();
        var (homeId, sharingId) = await PostSharedHome();

        // Act
        var foreign = await stranger.DeleteAsync($"{Paths.HomesPath}/sharings/{sharingId}");
        var missing = await stranger.DeleteAsync($"{Paths.HomesPath}/sharings/{Guid.NewGuid()}");

        // Assert
        await NoAccessAssertions.AssertSameNotFound(missing, foreign);
        Assert.Equal(sharingId, await GetSharingId(homeId));
    }

    [Fact]
    public async Task GuestWithoutTheRightGetsBadRequest()
    {
        // Arrange
        var guest = await CreateAdmin();
        var (homeId, sharingId) = await PostSharedHome();

        // Act
        var delete = await guest.DeleteAsync($"{Paths.HomesPath}/{homeId}");
        var sharings = await guest.GetAsync($"{Paths.HomesPath}/sharings?homeId={homeId}");
        var deleteSharing = await guest.DeleteAsync($"{Paths.HomesPath}/sharings/{sharingId}");

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, delete.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, sharings.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, deleteSharing.StatusCode);
    }

    private async Task<(Guid HomeId, Guid SharingId)> PostSharedHome()
    {
        var homeId = await PostHome();
        await PrepareHomeSharingForAdmin(homeId, DisplayPrivilege);

        return (homeId, await GetSharingId(homeId));
    }

    private async Task<Guid> GetSharingId(Guid homeId)
    {
        var owner = await CreateUser();
        var response = await owner.GetAsync($"{Paths.HomesPath}/sharings?homeId={homeId}");
        var sharings = JsonSerializer.Deserialize<HomeSharingResponse>(await response.Content.ReadAsStringAsync());

        return Assert.Single(sharings!.Items).SharingId;
    }

    private static HttpContent Invitation(Guid homeId) => RequestFactory
        .CreateFriendInvitation(homeId, "admin@gmail.com", DisplayPrivilege)
        .Serialize();

    private static JsonObject? Body(string method, string path) => (method, path) switch
    {
        ("PATCH", "") => RequestFactory.CreatePatchHome(name: Guid.NewGuid().ToString()),
        ("PATCH", _) => RequestFactory.CreatePatchRoom(name: "Stranger room"),
        ("POST", _) => RequestFactory.CreatePostRoom(name: "Stranger room"),
        ("PUT", _) => RequestFactory.CreatePutHomeBroker(Guid.NewGuid()),
        _ => null
    };

    private static Task<HttpResponseMessage> Send(HttpClient client, string method, string path, JsonObject? body)
        => client.SendAsync(new HttpRequestMessage(new HttpMethod(method), path) { Content = body?.Serialize() });
}
