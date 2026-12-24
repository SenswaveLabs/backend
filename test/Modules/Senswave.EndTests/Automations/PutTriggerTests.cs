using Senswave.TestInfrastructure.TestEnvironments.Base;

namespace Senswave.EndTests.Automations;

[Trait("Collection", "EndTest")]
public class PutTriggerTests(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        var entities = await SetUpTestEntities();

        // Act
        var response = await PutTrigger(client, entities.AutomationId, entities.OperationId2);

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task OwnerCanPutTriggerToAutomation()
    {
        // Arrange
        var client = await CreateUser();
        var entities = await SetUpTestEntities();

        // Act
        var response = await PutTrigger(client, entities.AutomationId, entities.OperationId2);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var triggers = await AutomationAssertions.GetTriggers(client, entities.AutomationId);
        Assert.Equal(2, triggers.Count);
        AutomationAssertions.AssertOperationTrigger(
            triggers.Single(x => x!["operationId"]!.GetValue<Guid>() == entities.OperationId2)!,
            entities.OperationId2);
    }

    [Fact]
    public async Task OwnerCanNotPutSecondTriggerOnTheSameOperation()
    {
        // Arrange
        var client = await CreateUser();
        var entities = await SetUpTestEntities();

        // Act
        var response = await PutTrigger(client, entities.AutomationId, entities.OperationId1);

        // Assert
        await AutomationAssertions.AssertError(response, HttpStatusCode.Conflict, "DuplicateTrigger");
        Assert.Single(await AutomationAssertions.GetTriggers(client, entities.AutomationId));
    }

    [Fact]
    public async Task OwnerCanNotPutTriggerTwice()
    {
        // Arrange
        var client = await CreateUser();
        var entities = await SetUpTestEntities();

        // Act
        var first = await PutTrigger(client, entities.AutomationId, entities.OperationId2);
        var second = await PutTrigger(client, entities.AutomationId, entities.OperationId2);

        // Assert
        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        await AutomationAssertions.AssertError(second, HttpStatusCode.Conflict, "DuplicateTrigger");
        Assert.Equal(2, (await AutomationAssertions.GetTriggers(client, entities.AutomationId)).Count);
    }

    [Fact]
    public async Task OwnerCanNotPutTriggerOnNotExistingOperation()
    {
        // Arrange
        var client = await CreateUser();
        var entities = await SetUpTestEntities();

        // Act
        var response = await PutTrigger(client, entities.AutomationId, Guid.NewGuid());

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task OwnerCanNotPutTriggerToNotExistingAutomation()
    {
        // Arrange
        var client = await CreateUser();
        var entities = await SetUpTestEntities();

        // Act
        var response = await PutTrigger(client, Guid.NewGuid(), entities.OperationId2);

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task OwnerCanNotPutTriggerWithInvalidType()
    {
        // Arrange
        var client = await CreateUser();
        var entities = await SetUpTestEntities();
        var request = CreateTrigger(entities.OperationId2);
        request.Type = "NotATrigger";

        // Act
        var response = await client.PutAsync($"{Paths.AutomationTriggersPath}/{entities.AutomationId}", request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task StrangerCanNotPutTrigger()
    {
        // Arrange
        var owner = await CreateUser();
        var stranger = await CreateIntruder();
        var entities = await SetUpTestEntities();

        // Act
        var response = await PutTrigger(stranger, entities.AutomationId, entities.OperationId2);

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Single(await AutomationAssertions.GetTriggers(owner, entities.AutomationId));
    }

    [Theory]
    [MemberData(nameof(HomePriviliges))]
    public async Task OnlyFriendWhoManagesHomeCanPutTrigger(string privilege)
    {
        // Arrange
        var owner = await CreateUser();
        var friend = await CreateAdmin();
        var entities = await SetUpTestEntities();
        await PrepareHomeSharingForAdmin(entities.HomeId, privilege);

        // Act
        var response = await PutTrigger(friend, entities.AutomationId, entities.OperationId2);

        // Assert
        Assert.Equal(privilege == ManagePrivilege ? HttpStatusCode.OK : HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(privilege == ManagePrivilege ? 2 : 1, (await AutomationAssertions.GetTriggers(owner, entities.AutomationId)).Count);
    }

    private static Task<HttpResponseMessage> PutTrigger(HttpClient client, Guid automationId, Guid operationId)
        => client.PutAsync($"{Paths.AutomationTriggersPath}/{automationId}", CreateTrigger(operationId).Serialize());
}
