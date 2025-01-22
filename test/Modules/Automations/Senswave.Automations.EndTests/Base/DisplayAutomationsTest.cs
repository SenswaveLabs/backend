//using Senswave.TestInfrastructure.TestEnvironments.Base;
//using Senswave.TestInfrastructure.TestSetup.Models;

//namespace Senswave.Automations.EndTests.Base;

//[Collection("Base E2E Tests Collection")]
//[Trait("Collection", "EndTest")]
//public class DisplayAutomationsTest(BaseTestEnvironment factory) : BaseFeatureTest(factory)
//{
//    [Fact]
//    public async Task ShouldBeSecuredEndpoint()
//    {
//        var client = CreateClient();
//        var guids = await BaseGuidsAutomation();

//        // Act
//        var response = await client.GetAsync($"{Paths.AutomationPath}/display?homeId={guids["home"]}");

//        // Assert
//        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
//    }

//    [Fact]
//    public async Task UserCanGetAutomations()
//    {
//        var client = CreateClient();
//        await AuthorizeClientAsUser(client);
//        var guids = await BaseGuidsAutomation();

//        // Act
//        var response = await client.GetAsync($"{Paths.AutomationPath}/display?homeId={guids["home"]}");
//        var idResponses = JsonSerializer.Deserialize<GetAutomationsResponse>(await response.Content.ReadAsStringAsync());
//        Assert.NotNull(idResponses);
//        var automationIds = idResponses.Items.Select(x => x.Id);

//        // Assert
//        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
//        Assert.Contains(guids["automation"], automationIds);
//    }

//    [Theory]
//    [MemberData(nameof(HomePriviliges))]
//    public async Task FriendWithProperPrivilegeCanGetAutomations(string privilege)
//    {
//        var friend = CreateClient();
//        await AuthorizeClientAsAdmin(friend);
//        var guids = await BaseGuidsAutomation();
//        await PrepareHomeSharingForAdmin(guids["home"], privilege);

//        // Act
//        var response = await friend.GetAsync($"{Paths.AutomationPath}/display?homeId={guids["home"]}");
//        var idResponses = JsonSerializer.Deserialize<GetAutomationsResponse>(await response.Content.ReadAsStringAsync());
//        Assert.NotNull(idResponses);
//        var automationIds = idResponses.Items.Select(x => x.Id);

//        // Assert
//        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
//        Assert.Contains(guids["automation"], automationIds);
//    }

//    [Fact]
//    public async Task MaliciousUserCanGetAutomations()
//    {
//        var malicious = CreateClient();
//        await AuthorizeClientAsAdmin(malicious);
//        var guids = await BaseGuidsAutomation();

//        // Act
//        var response = await malicious.GetAsync($"{Paths.AutomationPath}/display?homeId={guids["home"]}");

//        // Assert
//        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
//    }

//}