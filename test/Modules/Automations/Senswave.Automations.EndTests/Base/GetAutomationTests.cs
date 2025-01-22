//using Senswave.TestInfrastructure.TestEnvironments.Base;
//using Senswave.TestInfrastructure.TestSetup.Models;

//namespace Senswave.Automations.EndTests.Base;

//[Collection("Base E2E Tests Collection")]
//[Trait("Collection", "EndTest")]
//public class GetAutomationTests(BaseTestEnvironment factory) : BaseFeatureTest(factory)
//{

//    [Fact]
//    public async Task ShouldBeSecuredEndpoint()
//    {
//        // Arrange
//        var client = CreateClient();
//        var guids = await BaseGuidsAutomation();

//        // Act
//        var response = await client.GetAsync($"{Paths.AutomationPath}/{guids["automation"]}");

//        // Assert
//        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
//    }

//    [Fact]
//    public async Task UserCanGetAutomation()
//    {
//        // Arrange
//        var client = CreateClient();
//        var guids = await BaseGuidsAutomation();

//        // Act
//        await AuthorizeClientAsUser(client);
//        var response = await client.GetAsync($"{Paths.AutomationPath}/{guids["automation"]}");
//        var automationDto = JsonSerializer.Deserialize<IdResponse>(await response.Content.ReadAsStringAsync());

//        // Assert
//        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
//        Assert.NotNull(automationDto);
//        Assert.Equal(guids["automation"], automationDto.Id);
//    }


//    [Fact]
//    public async Task UserCanNotGetNotExistingAutomation()
//    {
//        // Arrange
//        var client = CreateClient();

//        // Act
//        await AuthorizeClientAsUser(client);
//        var response = await client.GetAsync($"{Paths.AutomationPath}/{Guid.NewGuid()}");

//        // Assert
//        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
//    }

//    [Fact]
//    public async Task MaliciousUserCanNotGetAutomation()
//    {
//        // Arrange
//        var client = CreateClient();
//        var guids = await BaseGuidsAutomation();

//        // Act
//        await AuthorizeClientAsIntruder(client);
//        var response = await client.GetAsync($"{Paths.AutomationPath}/{guids["automation"]}");

//        // Assert
//        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
//    }


//    [Theory]
//    [MemberData(nameof(HomePriviliges))]
//    public async Task UserWithProperPrivilegeCanGetAutomation(string privilege)
//    {
//        // Arrange
//        var client = CreateClient();
//        var guids = await BaseGuidsAutomation();

//        // Act
//        await PrepareHomeSharingForAdmin(guids["home"], privilege);
//        await AuthorizeClientAsAdmin(client);
//        var response = await client.GetAsync($"{Paths.AutomationPath}/{guids["automation"]}");
//        var automationDto = JsonSerializer.Deserialize<IdResponse>(await response.Content.ReadAsStringAsync());

//        // Assert
//        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
//        Assert.NotNull(automationDto);
//        Assert.Equal(guids["automation"], automationDto.Id);
//    }


//}