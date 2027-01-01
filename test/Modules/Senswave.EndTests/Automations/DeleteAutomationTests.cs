using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Automations.Infrastructure;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using System.Text.Json.Nodes;

namespace Senswave.EndTests.Automations;

[Trait("Collection", "EndTest")]
public class DeleteAutomationTests(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{

    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        var entities = await SetUpTestEntities();

        // Act
        var response = await client.DeleteAsync($"{Paths.AutomationPath}/{entities.AutomationId}");

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task OwnerCanDeleteAutomation()
    {
        // Arrange
        var client = await CreateUser();
        var entities = await SetUpTestEntities();

        // Act
        var response = await client.DeleteAsync($"{Paths.AutomationPath}/{entities.AutomationId}");
        var getResponse = await client.GetAsync($"{Paths.AutomationPath}/{entities.AutomationId}");

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
    }

    [Fact]
    public async Task CanNotDeleteNotExistingAutomation()
    {
        // Arrange
        var client = CreateUnauthorizedClient();

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.DeleteAsync($"{Paths.AutomationPath}/{Guid.NewGuid()}");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }


    [Theory]
    [MemberData(nameof(HomePriviliges))]
    public async Task OnlyFriendWhoManagesHomeCanDeleteAutomation(string privilege)
    {
        // Arrange
        var notOwner = CreateUnauthorizedClient();

        var entities = await SetUpTestEntities();

        // Act
        await AuthorizeClientAsAdmin(notOwner);
        await PrepareHomeSharingForAdmin(entities.HomeId, privilege);

        var response = await notOwner.DeleteAsync($"{Paths.AutomationPath}/{entities.AutomationId}");

        // Assert
        Assert.Equal(privilege == ManagePrivilege ? HttpStatusCode.NoContent : HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task DeleteAutomationShouldCascadeDeleteResultsAndConditionsThatBelongsToAutomation()
    {
        // Arrange
        var client = await CreateUser();
        var entities = await SetUpTestEntities();

        // Act
        var response = await client.DeleteAsync($"{Paths.AutomationPath}/{entities.AutomationId}");

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        using var scope = Factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AutomationsContext>();
        var condition = await context.AutomationConditions
            .FirstOrDefaultAsync(x => x.Id == entities.OperationId1);
        var result = await context.AutomationConditions
            .FirstOrDefaultAsync(x => x.Id == entities.OperationId2);

        var homeReference = await context.HomeReferences
            .Where(x => x.Automations.Any(a => a.Id == entities.AutomationId))
            .FirstOrDefaultAsync();

        Assert.Null(homeReference);
        Assert.Null(condition);
        Assert.Null(result);
    }

    [Fact]
    public async Task DeletingAnOperationDisablesTheAutomationsThatUseItAndAsksForAReview()
    {
        // Arrange
        var client = await CreateUser();
        var entities = await SetUpTestEntities();
        var (deleted, kept) = (entities.OperationId1, entities.OperationId2);
        var notUsed = await PostAutomation(entities.HomeId, [], [CreateResult(kept, JsonValue.Create(1))]);
        var operation = JsonNode.Parse(await client.GetStringAsync($"{Paths.OperationsPath}/{deleted}"))!;

        // Act
        var response = await client.DeleteAsync($"{Paths.OperationsPath}/{deleted}");

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        var automation = await AutomationAssertions.GetAutomation(client, entities.AutomationId);
        Assert.False(automation["isEnabled"]!.GetValue<bool>());
        Assert.True(automation["review"]!["requiresReview"]!.GetValue<bool>());
        Assert.Contains(operation["name"]!.GetValue<string>(), automation["review"]!["description"]!.GetValue<string>());
        Assert.Empty(automation["conditions"]!.AsArray());
        Assert.Equal(kept, Assert.Single(automation["results"]!.AsArray())!["operationId"]!.GetValue<Guid>());

        var untouched = await AutomationAssertions.GetAutomation(client, notUsed);
        Assert.True(untouched["isEnabled"]!.GetValue<bool>());
        Assert.False(untouched["review"]!["requiresReview"]!.GetValue<bool>());

        var enabled = await client.PutAsync(
            $"{Paths.AutomationPath}/{entities.AutomationId}/state", new JsonObject { ["isEnabled"] = true }.Serialize());
        Assert.Equal(HttpStatusCode.NoContent, enabled.StatusCode);

        automation = await AutomationAssertions.GetAutomation(client, entities.AutomationId);
        Assert.False(automation["review"]!["requiresReview"]!.GetValue<bool>());
    }
}
