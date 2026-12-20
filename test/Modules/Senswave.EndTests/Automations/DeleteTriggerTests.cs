using Senswave.TestInfrastructure.TestEnvironments.Base;

namespace Senswave.EndTests.Automations;

[Trait("Collection", "EndTest")]
public class DeleteTriggerTests(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var owner = await CreateUser();
        var client = CreateUnauthorizedClient();
        var entities = await SetUpTestEntities();
        var triggerId = await AddSecondTrigger(owner, entities);

        // Act
        var response = await client.DeleteAsync($"{Paths.AutomationTriggersPath}/{triggerId}");

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task OwnerCanDeleteTrigger()
    {
        // Arrange
        var client = await CreateUser();
        var entities = await SetUpTestEntities();
        var triggerId = await AddSecondTrigger(client, entities);

        // Act
        var response = await client.DeleteAsync($"{Paths.AutomationTriggersPath}/{triggerId}");

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        var trigger = Assert.Single(await AutomationAssertions.GetTriggers(client, entities.AutomationId))!;
        AutomationAssertions.AssertOperationTrigger(trigger, entities.OperationId1);
    }

    [Fact]
    public async Task OwnerCanNotDeleteLastTrigger()
    {
        // Arrange
        var client = await CreateUser();
        var entities = await SetUpTestEntities();
        var triggerId = await AutomationAssertions.GetFirstTriggerId(client, entities.AutomationId);

        // Act
        var response = await client.DeleteAsync($"{Paths.AutomationTriggersPath}/{triggerId}");

        // Assert
        await AutomationAssertions.AssertError(response, HttpStatusCode.BadRequest, "DeleteLastTrigger");
        Assert.Single(await AutomationAssertions.GetTriggers(client, entities.AutomationId));
    }

    [Fact]
    public async Task OwnerCanNotDeleteTriggerTwice()
    {
        // Arrange
        var client = await CreateUser();
        var entities = await SetUpTestEntities();
        var triggerId = await AddSecondTrigger(client, entities);

        // Act
        var first = await client.DeleteAsync($"{Paths.AutomationTriggersPath}/{triggerId}");
        var second = await client.DeleteAsync($"{Paths.AutomationTriggersPath}/{triggerId}");

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, first.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, second.StatusCode);
    }

    [Fact]
    public async Task OwnerCanNotDeleteNotExistingTrigger()
    {
        // Arrange
        var client = await CreateUser();

        // Act
        var response = await client.DeleteAsync($"{Paths.AutomationTriggersPath}/{Guid.NewGuid()}");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task StrangerCanNotDeleteTrigger()
    {
        // Arrange
        var owner = await CreateUser();
        var stranger = await CreateIntruder();
        var entities = await SetUpTestEntities();
        var triggerId = await AddSecondTrigger(owner, entities);

        // Act
        var response = await stranger.DeleteAsync($"{Paths.AutomationTriggersPath}/{triggerId}");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal(2, (await AutomationAssertions.GetTriggers(owner, entities.AutomationId)).Count);
    }

    [Theory]
    [MemberData(nameof(HomePriviliges))]
    public async Task FriendCanNotDeleteTrigger(string privilege)
    {
        // Arrange
        var owner = await CreateUser();
        var friend = await CreateAdmin();
        var entities = await SetUpTestEntities();
        var triggerId = await AddSecondTrigger(owner, entities);
        await PrepareHomeSharingForAdmin(entities.HomeId, privilege);

        // Act
        var response = await friend.DeleteAsync($"{Paths.AutomationTriggersPath}/{triggerId}");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal(2, (await AutomationAssertions.GetTriggers(owner, entities.AutomationId)).Count);
    }

    /// <summary>Adds a trigger on the result operation, so the automation has one to spare, and returns its id.</summary>
    private static async Task<Guid> AddSecondTrigger(HttpClient owner, BaseUserEntities entities)
    {
        var response = await owner.PutAsync(
            $"{Paths.AutomationTriggersPath}/{entities.AutomationId}",
            CreateTrigger(entities.OperationId2).Serialize());
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var triggers = await AutomationAssertions.GetTriggers(owner, entities.AutomationId);

        return triggers
            .Single(x => x!["operationId"]!.GetValue<Guid>() == entities.OperationId2)!["id"]!
            .GetValue<Guid>();
    }
}
