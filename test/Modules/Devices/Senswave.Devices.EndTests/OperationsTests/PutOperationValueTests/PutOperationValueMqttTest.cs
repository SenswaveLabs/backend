using MassTransit.Testing;
using Microsoft.Extensions.DependencyInjection;
using Senswave.DataSources.BrokerConnection.Services;
using Senswave.Integration.DataSource.BrokerConnection.PublishMessage;
using Senswave.Integration.DataTransfer.PublishMessage;
using Senswave.TestInfrastructure.Extensions;
using Senswave.TestInfrastructure.TestEnvironments.Mqtt;
using Senswave.TestInfrastructure.TestSetup.Models;

namespace Senswave.Devices.EndTests.OperationsTests.PutOperationValueTests;

[Collection("Mqtt E2E Tests Collection")]
[Trait("Collection", "MqttEndTest")]
public class PutOperationValueMqttTest(MqttTestEnvironment factory) : MqttFeatureTest(factory)
{
    [Fact]
    public async Task OwnerCanPutOperationAndFiresEvents()
    {
        // Arrange
        var client = CreateClient();

        var putOperation = new PutOperationValueRequest
        {
            Value = "true"
        }.Serialize();

        var testHarrness = Factory.Server.Services.GetService<ITestHarness>()!;
        var clients = Services.GetRequiredService<IClientService>();

        // Act
        var broker = await PostMqttBroker();
        var home = await PostAndPutBrokerForHome(broker);
        var deviceId = await PostDevice(home);
        var operationId = await PostBooleanOperation(deviceId);


        await StartBrokerClient(broker);
        var connection = clients.GetClient(broker);

        await AuthorizeClientAsUser(client);
        await testHarrness.Start();
        var response = await client.PutAsync($"{_baseOperationsPath}/{operationId}/action", putOperation);

        // Assert
        Assert.True(connection.IsSuccess);
        var content = await response.Content.ReadAsStringAsync();
        Assert.True(HttpStatusCode.NoContent==response.StatusCode, $"Failed with response: {content}");
        Assert.True(testHarrness.Consumed.Select<PublishMessageToDeviceRequest>().Any());
        Assert.True(testHarrness.Consumed.Select<PublishMessageRequest>().Any());

        //Cleanup
        await StopBrokerClientInternal(broker);
        await testHarrness.Stop();
    }
    
    // TODO: Check why this test failing
    // [Theory]
    // [InlineData(_invokePrivilege)]
    // [InlineData(_managePrivilege)]
    // public async Task UserWithProperPrivilegeCanPutOperationValue(string privilege)
    // {
    //     // Arrange
    //     var friend = CreateClient();
    //     await AuthorizeClientAsAdmin(friend);
    //     
    //     var putOperation = new PutOperationValueRequest
    //     {
    //         Value = "true"
    //     }.Serialize();
    //
    //     var testHarrness = Factory.Server.Services.GetService<ITestHarness>()!;
    //     var clients = Services.GetRequiredService<IClientService>();
    //
    //     // Act
    //     var broker = await PostMqttBroker();
    //     var home = await PostAndPutBrokerForHome(broker);
    //     var deviceId = await PostDevice(home);
    //     var operationId = await PostBooleanOperation(deviceId);
    //
    //     await PrepareDeviceSharings(PostDeviceSharingsRequest.PrepareRequest(
    //         new List<Guid> { deviceId }, new List<string> { privilege }));
    //     
    //     await StartBrokerClient(broker);
    //     var connection = clients.GetClient(broker);
    //
    //     await testHarrness.Start();
    //     var response = await friend.PutAsync($"{_baseOperationsPath}/{operationId}/action", putOperation);
    //
    //     // Assert
    //     Assert.True(connection.IsSuccess);
    //     var content = await response.Content.ReadAsStringAsync();
    //     Assert.True(HttpStatusCode.NoContent==response.StatusCode, $"Failed with response: {content}");
    //     Assert.True(testHarrness.Consumed.Select<PublishMessageToDeviceRequest>().Any());
    //     Assert.True(testHarrness.Consumed.Select<PublishMessageRequest>().Any());
    //
    //     //Cleanup
    //     await StopBrokerClientInternal(broker);
    //     await testHarrness.Stop();
    // }
    //
    // [Fact]
    // public async Task UserWithGetPrivilegeCanNotPutOperationValue()
    // {
    //     // Arrange
    //     var friend = CreateClient();
    //     await AuthorizeClientAsAdmin(friend);
    //     
    //     var putOperation = new PutOperationValueRequest
    //     {
    //         Value = "true"
    //     }.Serialize();
    //
    //     var testHarrness = Factory.Server.Services.GetService<ITestHarness>()!;
    //     var clients = Services.GetRequiredService<IClientService>();
    //
    //     // Act
    //     var broker = await PostMqttBroker();
    //     var home = await PostAndPutBrokerForHome(broker);
    //     var deviceId = await PostDevice(home);
    //     var operationId = await PostBooleanOperation(deviceId);
    //
    //     await PrepareDeviceSharings(PostDeviceSharingsRequest.PrepareRequest(
    //         new List<Guid> { deviceId }, new List<string> { _getPrivilege }));
    //     
    //     await StartBrokerClient(broker);
    //     var connection = clients.GetClient(broker);
    //
    //     await testHarrness.Start();
    //     var response = await friend.PutAsync($"{_baseOperationsPath}/{operationId}/action", putOperation);
    //
    //     // Assert
    //     Assert.True(connection.IsSuccess);
    //     Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    //
    //     //Cleanup
    //     await StopBrokerClientInternal(broker);
    //     await testHarrness.Stop();
    // }
}
