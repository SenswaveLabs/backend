//using System.Net;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.Extensions.DependencyInjection;
//using System.Text.Json;
//using Senswave.Automations.Infrastructure;
//using Senswave.TestInfrastructure.Extensions;
//using Senswave.TestInfrastructure.TestEnvironments.Base;
//using Senswave.TestInfrastructure.TestSetup.Models;
//using Xunit;

//namespace Senswave.Automations.EndTests.Base;

//[Collection("Base E2E Tests Collection")]
//[Trait("Collection", "EndTest")]
//public class PostAutomationTest(BaseTestEnvironment factory) : BaseFeatureTest(factory)
//{
//    [Fact]
//    public async Task ShouldBeSecuredEndpoint()
//    {
//        var client = CreateClient();
//        var guids = await BaseGuidsAutomation(false);

//        var request = CreateRequest(guids["home"], guids["conditionOperation"],
//            guids["resultOperation"]);

//        // Act
//        var response = await client.PostAsync(Paths.AutomationPath, request.Serialize());

//        // Assert
//        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
//    }

//    [Fact]
//    public async Task UserCanPostAutomation()
//    {
//        var client = CreateClient();
//        await AuthorizeClientAsUser(client);
//        var guids = await BaseGuidsAutomation(false);

//        var request = CreateRequest(guids["home"], guids["conditionOperation"],
//            guids["resultOperation"]);

//        // Act
//        var response = await client.PostAsync(Paths.AutomationPath, request.Serialize());
//        var responseDto = JsonSerializer.Deserialize<IdResponse>(await response.Content.ReadAsStringAsync());
//        Assert.NotNull(responseDto);

//        var scope = Factory.Services.CreateScope();
//        var context = scope.ServiceProvider.GetRequiredService<AutomationsContext>();
//        var automation = await context.Automations
//            .FirstOrDefaultAsync(x => x.Id == responseDto!.Id);

//        // Assert
//        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
//        Assert.NotNull(automation);
//    }

//    [Fact]
//    public async Task CanNotHaveTwoAutomationsWithTheSameNameAmongOneHome()
//    {
//        var client = CreateClient();
//        await AuthorizeClientAsUser(client);
//        var guids = await BaseGuidsAutomation(false);

//        var request = CreateRequest(guids["home"], guids["conditionOperation"],
//            guids["resultOperation"]);

//        // Act
//        var response = await client.PostAsync(Paths.AutomationPath, request.Serialize());
//        var copyPost = await client.PostAsync(Paths.AutomationPath, request.Serialize());

//        var responseDto = JsonSerializer.Deserialize<IdResponse>(await response.Content.ReadAsStringAsync());
//        Assert.NotNull(responseDto);

//        var scope = Factory.Services.CreateScope();
//        var context = scope.ServiceProvider.GetRequiredService<AutomationsContext>();
//        var automation = await context.Automations
//            .FirstOrDefaultAsync(x => x.Id == responseDto!.Id);

//        // Assert
//        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
//        Assert.Equal(HttpStatusCode.Conflict, copyPost.StatusCode);
//        Assert.NotNull(automation);
//    }

//    [Fact]
//    public async Task CanNotExistsAutomationWithBadConditionConfiguration()
//    {
//        var client = CreateClient();
//        await AuthorizeClientAsUser(client);
//        var guids = await BaseGuidsAutomation(false);

//        var request = CreateRequest(guids["home"], guids["conditionOperation"],
//            guids["resultOperation"]);
//        request.Conditions[0].ConditionConfiguration = "{\"definitelyWrongConfiguration\" : 25}";

//        // Act
//        var serialized = request.Serialize();
//        var str = await serialized.ReadAsStringAsync();
//        var response = await client.PostAsync(Paths.AutomationPath, serialized);

//        // Assert
//        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
//    }

//    [Theory]
//    [InlineData(_managePrivilege, _actionPrivilege)]
//    [InlineData(_managePrivilege, _managePrivilege)]
//    public async Task FriendWithProperPrivilegeCanPostAutomation(string homePrivilege, string privilege)
//    {
//        var friend = CreateClient();
//        await AuthorizeClientAsAdmin(friend);

//        var guids = await BaseGuidsAutomation(false);
//        await PrepareHomeSharingForAdmin(guids["home"], homePrivilege);
//        await PrepareDeviceSharing(privilege, guids["device"]);

//        var request = CreateRequest(guids["home"], guids["conditionOperation"],
//            guids["resultOperation"]);
//        request.Conditions[0].ConditionConfiguration = "{\"definitelyWrongConfiguration\" : 25}";

//        // Act
//        var response = await friend.PostAsync(Paths.AutomationPath, request.Serialize());

//        // Assert
//        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
//    }


//    [Theory]
//    [InlineData(_displayPrivilege, _displayPrivilege)]
//    [InlineData(_displayPrivilege, _actionPrivilege)]
//    [InlineData(_displayPrivilege, _managePrivilege)]
//    [InlineData(_managePrivilege, _displayPrivilege)]
//    public async Task FriendWithNonProperPrivilegeCanNotPostAutomation(string homePrivilege, string devicePrivilege)
//    {
//        var friend = CreateClient();
//        await AuthorizeClientAsAdmin(friend);

//        var guids = await BaseGuidsAutomation(false);
//        await PrepareHomeSharingForAdmin(guids["home"], homePrivilege);
//        await PrepareDeviceSharing(devicePrivilege, guids["device"]);

//        var request = CreateRequest(guids["home"], guids["conditionOperation"],
//            guids["resultOperation"]);
//        request.Conditions[0].ConditionConfiguration = "{\"definitelyWrongConfiguration\" : 25}";

//        // Act
//        var response = await friend.PostAsync(Paths.AutomationPath, request.Serialize());

//        // Assert
//        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
//    }

//    private PostAutomationRequest CreateRequest(Guid homeId, Guid conditionOperationId, Guid resultOperationId) => new()
//    {
//        HomeId = homeId,
//        Name = Guid.NewGuid().ToString()[1..30],
//        Icon = "gear",
//        ConditionConnector = "And",
//        Conditions = [CreateCondition(conditionOperationId)],
//        Results = [CreateResult(resultOperationId)]
//    };
//}