using Senswave.TestInfrastructure.TestEnvironments.Base;
using System.Text.Json.Nodes;

namespace Senswave.EndTests.Devices.Widgets;

[Trait("Collection", "EndTest")]
public class GetWidgetValuesTests(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    private static readonly DateTime Start = new(2026, 12, 1, 12, 0, 0, DateTimeKind.Utc);

    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        var (_, _, _, widgetId) = await Arrange();

        // Act
        var response = await client.GetAsync($"{Paths.WidgetsPath}/{widgetId}/values");

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Theory]
    [MemberData(nameof(DevicePrivileges))]
    public async Task FriendCanGetValues(string privilege)
    {
        // Arrange
        var friend = CreateUnauthorizedClient();
        var (homeId, deviceId, operationId, widgetId) = await Arrange();
        await SetOperationValue(operationId, 7, DateTime.UtcNow.AddMinutes(-1));
        await PrepareHomeSharingForAdmin(homeId);
        await PrepareDeviceSharing(privilege, deviceId);
        await AuthorizeClientAsAdmin(friend);

        // Act
        var response = await friend.GetAsync($"{Paths.WidgetsPath}/{widgetId}/values");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal([7], (await ReadItems(response)).Select(item => item["value"]!.GetValue<double>()));
    }

    [Fact]
    public async Task PagesStartWithTheNewestValues()
    {
        // Arrange
        var user = CreateUnauthorizedClient();
        await AuthorizeClientAsUser(user);
        var (_, _, operationId, widgetId) = await Arrange();
        var url = $"{Paths.WidgetsPath}/{widgetId}/values?pageSize=2";

        foreach (var hour in new[] { 1, 0, 2 })
            await SetOperationValue(operationId, hour, Start.AddHours(hour));

        // Act
        var first = await user.GetAsync(url);
        var second = await user.GetAsync(url + "&page=2");
        var afterLast = await user.GetAsync(url + "&page=3");

        // Assert
        Assert.Equal([2, 1], (await ReadItems(first)).Select(item => item["value"]!.GetValue<double>()));
        Assert.Equal([0], (await ReadItems(second)).Select(item => item["value"]!.GetValue<double>()));
        var page = JsonNode.Parse(await first.Content.ReadAsStringAsync())!;
        Assert.Equal(1, page["page"]!.GetValue<int>());
        Assert.Equal(2, page["pageSize"]!.GetValue<int>());
        Assert.Equal(3, page["totalCount"]!.GetValue<int>());
        Assert.Equal(Start.AddHours(1), page["fromUtc"]!.GetValue<DateTime>().ToUniversalTime());
        Assert.Equal(Start.AddHours(2), page["toUtc"]!.GetValue<DateTime>().ToUniversalTime());
        var empty = JsonNode.Parse(await afterLast.Content.ReadAsStringAsync())!;
        Assert.Empty(empty["items"]!.AsArray());
        Assert.Null(empty["fromUtc"]);
        Assert.Null(empty["toUtc"]);
    }

    [Theory]
    [InlineData("page=0")]
    [InlineData("page=2147483647")]
    [InlineData("pageSize=0")]
    [InlineData("pageSize=1001")]
    public async Task PageOutOfRangeIsRefused(string query)
    {
        // Arrange
        var user = CreateUnauthorizedClient();
        await AuthorizeClientAsUser(user);
        var (_, _, _, widgetId) = await Arrange();

        // Act
        var response = await user.GetAsync($"{Paths.WidgetsPath}/{widgetId}/values?{query}");

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task OtherWidgetTypesAreRefused()
    {
        // Arrange
        var user = CreateUnauthorizedClient();
        await AuthorizeClientAsUser(user);
        var (_, deviceId, _, _) = await Arrange();
        var switchId = await PostSwitchWidget(await PostBooleanOperation(deviceId));

        // Act
        var response = await user.GetAsync($"{Paths.WidgetsPath}/{switchId}/values");

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains("WidgetTypeNotSupported", await response.Content.ReadAsStringAsync(), StringComparison.Ordinal);
    }

    private async Task<(Guid HomeId, Guid DeviceId, Guid OperationId, Guid WidgetId)> Arrange()
    {
        var homeId = await PostHomeWithBroker();
        var deviceId = await PostDevice(homeId);
        var operationId = await PostNumberOperation(deviceId);
        var widgetId = await PostTimeSeriesGraphWidget(operationId);

        return (homeId, deviceId, operationId, widgetId);
    }

    private static async Task<List<JsonNode>> ReadItems(HttpResponseMessage response)
        => [.. JsonNode.Parse(await response.Content.ReadAsStringAsync())!["items"]!.AsArray().Select(item => item!)];
}
