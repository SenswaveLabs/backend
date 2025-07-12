// using Senswave.TestInfrastructure.TestEnvironments.Base;
// using Senswave.TestInfrastructure.TestSetup.Models;
//
// namespace Senswave.Automations.EndTests.Base;
//
// [Collection("Base E2E Tests Collection")]
// [Trait("Collection", "EndTest")]
// public class AutomationStateTests(BaseTestEnvironment factory) : BaseFeatureTest(factory)
// {
//     [Fact]
//     public async Task ShouldBeSecuredEndpoint()
//     {
//         // Arrange
//         var client = CreateClient();
//
//         var guids = await BaseGuidsAutomation();
//
//         // Act
//         var request = Request();
//         var response = await client.PutAsync($"{Paths.AutomationPath}/{guids["automation"]}/state", request.Serialize());
//
//         // Assert
//         Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
//     }
//
//     [Fact]
//     public async Task UserEnableAutomation()
//     {
//         // Arrange
//         var isAutomationEnable = false;
//         var client = CreateClient();
//
//         var guids = await BaseGuidsAutomation();
//
//         // Act
//         await AuthorizeClientAsUser(client);
//         var request = Request(false);
//         var response = await client.PutAsync($"{Paths.AutomationPath}/{guids["automation"]}/state", request.Serialize());
//
//         var getResponse = await client.GetAsync($"{Paths.AutomationPath}/{guids["automation"]}");
//
//         // Assert
//         Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
//         await AssertAutomationIsEnableProperty(guids["automation"], getResponse, isAutomationEnable);
//     }
//
//     [Fact]
//     public async Task MaliciousUserCanNotEnableAutomation()
//     {
//         // Arrange
//         var isAutomationEnable = true;
//         var client = CreateClient();
//         var malicious = CreateClient();
//         var guids = await BaseGuidsAutomation();
//
//         // Act
//         await AuthorizeClientAsUser(client);
//         await AuthorizeClientAsIntruder(malicious);
//         var request = Request(false);
//         var response = await malicious.PutAsync($"{Paths.AutomationPath}/{guids["automation"]}/state", request.Serialize());
//
//         var getResponse = await client.GetAsync($"{Paths.AutomationPath}/{guids["automation"]}");
//
//         // Assert
//         Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
//         await AssertAutomationIsEnableProperty(guids["automation"], getResponse, isAutomationEnable);
//     }
//
//
//     [Fact]
//     public async Task UserWithManagePrivilegeCanEnableAutomation()
//     {
//         // Arrange
//         var isAutomationEnable = false;
//         var client = CreateClient();
//         var guids = await BaseGuidsAutomation();
//
//         // Act
//         await AuthorizeClientAsUser(client);
//         await PrepareHomeSharingForAdmin(guids["home"], _managePrivilege);
//         var request = Request(false);
//         var response = await client.PutAsync($"{Paths.AutomationPath}/{guids["automation"]}/state", request.Serialize());
//
//         var getResponse = await client.GetAsync($"{Paths.AutomationPath}/{guids["automation"]}");
//
//         // Assert
//         Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
//         await AssertAutomationIsEnableProperty(guids["automation"], getResponse, isAutomationEnable);
//     }
//
//     [Fact]
//     public async Task UserWithDisplayPrivilegeCanNotEnableAutomation()
//     {
//         // Arrange
//         var isAutomationEnable = true;
//         var client = CreateClient();
//         var malicious = CreateClient();
//         var guids = await BaseGuidsAutomation();
//
//         // Act
//         await AuthorizeClientAsUser(client);
//         await AuthorizeClientAsAdmin(malicious);
//         await PrepareHomeSharingForAdmin(guids["home"], _displayPrivilege);
//         var request = Request(false);
//         var response = await malicious.PutAsync($"{Paths.AutomationPath}/{guids["automation"]}/state", request.Serialize());
//
//         var getResponse = await client.GetAsync($"{Paths.AutomationPath}/{guids["automation"]}");
//
//         // Assert
//         Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
//         await AssertAutomationIsEnableProperty(guids["automation"], getResponse, isAutomationEnable);
//     }
//
//     private async Task AssertAutomationIsEnableProperty(Guid automationId, HttpResponseMessage response, bool isEnabledAnswer)
//     {
//         var jsonObj = JObject.Parse(await response.Content.ReadAsStringAsync());
//         var id = jsonObj["id"]?.ToString();
//         var isEnable = jsonObj["isEnabled"]?.ToString();
//
//         Assert.Equal(automationId.ToString(), id);
//         Assert.Equal(isEnabledAnswer.ToString(), isEnable);
//     }
//
//     private EnableAutomationRequest Request(bool isEnabled = false)
//         => new EnableAutomationRequest
//         {
//             IsEnabled = isEnabled
//         };
// }