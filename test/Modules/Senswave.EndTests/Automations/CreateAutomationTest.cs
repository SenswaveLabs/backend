using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Automations.Infrastructure;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestSetup.Models.Automations;
using Senswave.TestInfrastructure.TestSetup.Models.Common;
using System.Text.Json.Nodes;

namespace Senswave.EndTests.Automations;

[Trait("Collection", "EndTest")]
public class CreateAutomationTest(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        var client = CreateUnauthorizedClient();

        var request = await SetUpTestAndCreateAutomationRequest();

        // Act
        var response = await client.PostAsync(Paths.AutomationPath, request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task UserCanPostAutomation()
    {
        var client = CreateUnauthorizedClient(); ;
        await AuthorizeClientAsUser(client);

        var request = await SetUpTestAndCreateAutomationRequest();

        // Act
        var response = await client.PostAsync(Paths.AutomationPath, request.Serialize());
        var responseDto = JsonSerializer.Deserialize<IdResponse>(await response.Content.ReadAsStringAsync());
        Assert.NotNull(responseDto);

        using var scope = Factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AutomationsContext>();
        var automation = await context.Automations
            .FirstOrDefaultAsync(x => x.Id == responseDto!.Id);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(automation);
    }

    [Fact]
    public async Task CanNotHaveTwoAutomationsWithTheSameNameAmongOneHome()
    {
        var client = CreateUnauthorizedClient();
        await AuthorizeClientAsUser(client);

        var entities = await SetUpTestEntities();
        var request = await SetUpTestAndCreateAutomationRequest(entities);

        // Act
        var response = await client.PostAsync(Paths.AutomationPath, request.Serialize());
        var copyPost = await client.PostAsync(Paths.AutomationPath, request.Serialize());

        var responseDto = JsonSerializer.Deserialize<IdResponse>(await response.Content.ReadAsStringAsync());
        Assert.NotNull(responseDto);

        using var scope = Factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AutomationsContext>();
        var automation = await context.Automations
            .FirstOrDefaultAsync(x => x.Id == responseDto!.Id);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, copyPost.StatusCode);
        Assert.NotNull(automation);
    }

    [Fact]
    public async Task CanNotExistsAutomationWithBadConditionConfiguration()
    {
        var client = CreateUnauthorizedClient();
        await AuthorizeClientAsUser(client);

        var request = await SetUpTestAndCreateAutomationRequest();
        request.Conditions[0].Configuration = new JsonObject
        {
            ["definitelyWrongConfiguration"] = 25
        };

        // Act
        var serialized = request.Serialize();
        var response = await client.PostAsync(Paths.AutomationPath, serialized);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Theory]
    [InlineData(ManagePrivilege, ActionPrivilege)]
    [InlineData(ManagePrivilege, ManagePrivilege)]
    public async Task FriendWithProperPrivilegeCanPostAutomation(string homePrivilege, string privilege)
    {
        var friend = CreateUnauthorizedClient();
        await AuthorizeClientAsAdmin(friend);

        var entities = await SetUpTestEntities();

        await PrepareHomeSharingForAdmin(entities.HomeId, homePrivilege);
        await PrepareDeviceSharing(privilege, entities.DeviceId);

        var request = await SetUpTestAndCreateAutomationRequest(entities);

        // Act
        var response = await friend.PostAsync(Paths.AutomationPath, request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }


    [Theory]
    [InlineData(DisplayPrivilege, DisplayPrivilege)]
    [InlineData(DisplayPrivilege, ActionPrivilege)]
    [InlineData(DisplayPrivilege, ManagePrivilege)]
    [InlineData(ManagePrivilege, DisplayPrivilege)]
    public async Task FriendWithNonProperPrivilegeCanNotPostAutomation(string homePrivilege, string devicePrivilege)
    {
        var friend = CreateUnauthorizedClient();
        await AuthorizeClientAsAdmin(friend);

        var entities = await SetUpTestEntities();

        await PrepareHomeSharingForAdmin(entities.HomeId, homePrivilege);
        await PrepareDeviceSharing(devicePrivilege, entities.DeviceId);

        var request = await SetUpTestAndCreateAutomationRequest(entities);

        // Act
        var response = await friend.PostAsync(Paths.AutomationPath, request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task GetReturnsTriggersOfPostedAutomation()
    {
        // Arrange
        var client = await CreateUser();
        var entities = await SetUpTestEntities();
        var request = await SetUpTestAndCreateAutomationRequest(entities);

        // Act
        var response = await client.PostAsync(Paths.AutomationPath, request.Serialize());
        var responseDto = JsonSerializer.Deserialize<IdResponse>(await response.Content.ReadAsStringAsync());

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(responseDto);
        var automation = await AutomationAssertions.GetAutomation(client, responseDto.Id);
        AutomationAssertions.AssertNewAutomationContract(automation, entities.OperationId1);
    }

    [Fact]
    public async Task CanNotPostAutomationWithoutTriggers()
    {
        // Arrange
        var client = await CreateUser();
        var request = await SetUpTestAndCreateAutomationRequest();
        request.Triggers = [];

        // Act
        var response = await client.PostAsync(Paths.AutomationPath, request.Serialize());

        // Assert
        // The FluentValidation code of the GreaterThan(0) rule on the trigger count.
        await AutomationAssertions.AssertError(response, HttpStatusCode.BadRequest, "GreaterThanValidator");
    }

    [Fact]
    public async Task CanNotPostAutomationWithTwoTriggersOnTheSameOperation()
    {
        // Arrange
        var client = await CreateUser();
        var entities = await SetUpTestEntities();
        var request = await SetUpTestAndCreateAutomationRequest(entities);
        request.Triggers = [CreateTrigger(entities.OperationId1), CreateTrigger(entities.OperationId1)];

        // Act
        var response = await client.PostAsync(Paths.AutomationPath, request.Serialize());

        // Assert
        await AutomationAssertions.AssertError(response, HttpStatusCode.BadRequest, "DuplicateTrigger");
    }

    [Fact]
    public async Task CanNotPostAutomationWithMoreThanSevenTriggers()
    {
        // Arrange
        var client = await CreateUser();
        var request = await SetUpTestAndCreateAutomationRequest();
        request.Triggers = Enumerable.Range(0, 8).Select(_ => CreateTrigger(Guid.NewGuid())).ToList();

        // Act
        var response = await client.PostAsync(Paths.AutomationPath, request.Serialize());

        // Assert
        // The FluentValidation code of the LessThanOrEqualTo(7) rule on the trigger count.
        await AutomationAssertions.AssertError(response, HttpStatusCode.BadRequest, "LessThanOrEqualValidator");
    }

    [Fact]
    public async Task CanNotPostAutomationWithTriggerWithoutOperation()
    {
        // Arrange
        var client = await CreateUser();
        var request = await SetUpTestAndCreateAutomationRequest();
        request.Triggers = [CreateTrigger(Guid.Empty)];

        // Act
        var response = await client.PostAsync(Paths.AutomationPath, request.Serialize());

        // Assert
        // A bad request, not a missing operation (404).
        await AutomationAssertions.AssertError(response, HttpStatusCode.BadRequest, "NotEqualValidator");
    }

    [Fact]
    public async Task UserCanPostAutomationWithoutConditions()
    {
        // Arrange
        var client = await CreateUser();
        var request = await SetUpTestAndCreateAutomationRequest();
        request.Conditions = [];

        // Act
        var response = await client.PostAsync(Paths.AutomationPath, request.Serialize());
        var responseDto = JsonSerializer.Deserialize<IdResponse>(await response.Content.ReadAsStringAsync());

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(responseDto);
        var automation = await AutomationAssertions.GetAutomation(client, responseDto.Id);
        Assert.Empty(automation["conditions"]!.AsArray());
        Assert.Single(automation["triggers"]!.AsArray());
    }

    [Fact]
    public async Task CanNotPostAutomationWithTriggerOnNotExistingOperation()
    {
        // Arrange
        var client = await CreateUser();
        var request = await SetUpTestAndCreateAutomationRequest();
        request.Triggers = [CreateTrigger(Guid.NewGuid())];

        // Act
        var response = await client.PostAsync(Paths.AutomationPath, request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    private async Task<CreateAutomationRequest> SetUpTestAndCreateAutomationRequest(BaseUserEntities? entities = null)
    {
        entities ??= await SetUpTestEntities();

        return new CreateAutomationRequest
        {
            HomeId = entities.Value.HomeId,
            Name = Guid.NewGuid().ToString()[1..30],
            Icon = "gear",
            Triggers = [CreateTrigger(entities.Value.OperationId1)],
            Conditions = [CreateCondition(entities.Value.OperationId1)],
            Results = [CreateResult(entities.Value.OperationId2, JsonValue.Create(1))]
        };

    }

}
