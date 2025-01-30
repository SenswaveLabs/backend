using Senswave.TestInfrastructure.TestEnvironments.Base;

namespace Senswave.Devices.EndTests.Base.Widgets;

[Collection("Base E2E Tests Collection")]
[Trait("Collection", "EndTest")]
public class GetWidgetTest(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = CreateClient();
        var (_, _, _, widget) = await Arrange();

        // Act
        var response = await client.GetAsync($"{Paths.WidgetsPath}/{widget}");

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task OwnerCanGetWidget()
    {
        // Arrange
        var client = CreateClient();
        var (_, _, _, widget) = await Arrange();

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.GetAsync($"{Paths.WidgetsPath}/{widget}");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task MalciousCanNotGetWidget()
    {
        // Arrange
        var malcious = CreateClient();
        var (_, _, _, widget) = await Arrange();

        // Act
        await AuthorizeClientAsAdmin(malcious);
        var response = await malcious.GetAsync($"{Paths.WidgetsPath}/{widget}");

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Theory]
    [MemberData(nameof(DevicePrivileges))]
    public async Task FriendCanGetWidget(string privilege)
    {
        // Arrange
        var friend = CreateClient();
        var (home, device, _, widget) = await Arrange();
        await PrepareHomeSharingForAdmin(home);
        await PrepareDeviceSharing(privilege, device);

        // Act
        await AuthorizeClientAsAdmin(friend);
        var response = await friend.GetAsync($"{Paths.WidgetsPath}/{widget}");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    private async Task<(Guid, Guid, Guid, Guid)> Arrange()
    {
        var home = await PostHomeWithBroker();
        var device = await PostDevice(home);
        var operation = await PostBooleanOperation(device);
        var widget = await PostButtonWidget(operation);

        return (home, device, operation, widget);
    }
}