using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestSetup.Models.Automations;
using System.Text.Json.Nodes;

namespace Senswave.EndTests.Automations;

[Trait("Collection", "EndTest")]
public class DisplayAutomationsTest(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        var client = CreateUnauthorizedClient();
        var entities = await SetUpTestEntities();

        // Act
        var response = await client.GetAsync($"{Paths.AutomationPath}/display?homeId={entities.HomeId}");

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task UserCanGetAutomations()
    {
        var client = await CreateUser();
        var entities = await SetUpTestEntities();

        // Act
        var response = await client.GetAsync($"{Paths.AutomationPath}/display?homeId={entities.HomeId}");
        var idResponses = JsonSerializer.Deserialize<GetAutomationsResponse>(await response.Content.ReadAsStringAsync());
        Assert.NotNull(idResponses);
        var automationIds = idResponses.Items.Select(x => x.Id);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains(entities.AutomationId, automationIds);
    }

    [Fact]
    public async Task DisplayReturnsTriggersWithoutConditionConnector()
    {
        // Arrange
        var client = await CreateUser();
        var entities = await SetUpTestEntities();

        // Act
        var response = await client.GetAsync($"{Paths.AutomationPath}/display?homeId={entities.HomeId}");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var items = JsonNode.Parse(await response.Content.ReadAsStringAsync())!["items"]!.AsArray();
        var automation = items.Single(item => item!["id"]!.GetValue<Guid>() == entities.AutomationId)!.AsObject();
        AutomationAssertions.AssertNewAutomationContract(automation, entities.OperationId1);
    }

    [Fact]
    public async Task DisplayReturnsEveryPartOfEachAutomationOnce()
    {
        // Arrange
        var client = await CreateUser();
        var entities = await SetUpTestEntities();
        var otherOperationId = await PostBooleanOperation(entities.DeviceId);
        Guid[] operationIds = [entities.OperationId1, otherOperationId];
        var automationId = await PostAutomation(
            entities.HomeId,
            [.. operationIds.Select(id => CreateCondition(id))],
            [.. operationIds.Select(id => CreateResult(id, JsonValue.Create(true)))],
            [.. operationIds.Select(CreateTrigger)]);

        // Act
        var response = await client.GetAsync($"{Paths.AutomationPath}/display?homeId={entities.HomeId}");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var items = JsonNode.Parse(await response.Content.ReadAsStringAsync())!["items"]!.AsArray();
        Assert.Equal(2, items.Count);
        var automation = items.Single(item => item!["id"]!.GetValue<Guid>() == automationId)!;

        foreach (var part in new[] { "triggers", "conditions", "results" })
        {
            var ids = automation[part]!.AsArray().Select(x => x!["operationId"]!.GetValue<Guid>());
            Assert.Equal(operationIds.Order(), ids.Order());
        }
    }

    [Theory]
    [MemberData(nameof(HomePriviliges))]
    public async Task FriendWithProperPrivilegeCanGetAutomations(string privilege)
    {
        var friend = CreateUnauthorizedClient();
        await AuthorizeClientAsAdmin(friend);
        var entities = await SetUpTestEntities();
        await PrepareHomeSharingForAdmin(entities.HomeId, privilege);

        // Act
        var response = await friend.GetAsync($"{Paths.AutomationPath}/display?homeId={entities.HomeId}");
        var idResponses = JsonSerializer.Deserialize<GetAutomationsResponse>(await response.Content.ReadAsStringAsync());
        Assert.NotNull(idResponses);
        var automationIds = idResponses.Items.Select(x => x.Id);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains(entities.AutomationId, automationIds);
    }

    [Fact]
    public async Task MaliciousUserCanGetAutomations()
    {
        var malicious = CreateUnauthorizedClient();
        await AuthorizeClientAsAdmin(malicious);
        var entities = await SetUpTestEntities();

        // Act
        var response = await malicious.GetAsync($"{Paths.AutomationPath}/display?homeId={entities.HomeId}");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Contains("\"AutomationsNotFound\"", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task OwnerGetsEmptyListForHomeWithoutAutomations()
    {
        var client = await CreateUser();
        var homeId = await PostHome();

        // Act
        var response = await client.GetAsync($"{Paths.AutomationPath}/display?homeId={homeId}");
        var automations = JsonSerializer.Deserialize<GetAutomationsResponse>(await response.Content.ReadAsStringAsync());

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(automations);
        Assert.Empty(automations.Items);
    }

    [Fact]
    public async Task SharedUserGetsEmptyListForHomeWithoutAutomations()
    {
        var friend = CreateUnauthorizedClient();
        await AuthorizeClientAsAdmin(friend);
        var homeId = await PostHome();
        await PrepareHomeSharingForAdmin(homeId, DisplayPrivilege);

        // Act
        var response = await friend.GetAsync($"{Paths.AutomationPath}/display?homeId={homeId}");
        var automations = JsonSerializer.Deserialize<GetAutomationsResponse>(await response.Content.ReadAsStringAsync());

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(automations);
        Assert.Empty(automations.Items);
    }

    [Fact]
    public async Task StrangerGetsNotFoundForHomeWithoutAutomations()
    {
        var stranger = CreateUnauthorizedClient();
        await AuthorizeClientAsAdmin(stranger);
        var homeId = await PostHome();

        // Act
        var response = await stranger.GetAsync($"{Paths.AutomationPath}/display?homeId={homeId}");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
