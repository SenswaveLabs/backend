using MassTransit.Testing;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Integration.Messaging.ToDevice;
using Senswave.Integration.Messaging.ToUser;
using Senswave.TestInfrastructure.BaseTest;
using Senswave.TestInfrastructure.Extensions;

namespace Senswave.Devices.EndTests.OperationsTests.PutOperationValueTests;


[Collection("Sequential")]
public class PutOperationValueTest(TestApiFactory factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = Factory.CreateClient();
        var putOperation = new PutOperationValueRequest
        {
            Value = ""
        }.Serialize();

        // Act
        var broker = await PostBroker();
        var home = await PostHome();
        await PutBrokerForHome(broker, home);
        var deviceId = await PostDevice(home);
        var operationId = await PostBooleanOperation(deviceId);
        var response = await client.PutAsync($"{_baseOperationsPath}/{operationId}/action", putOperation);

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task OwnerCanPutOperation()
    {
        // Arrange
        var client = Factory.CreateClient();

        var putOperation = new PutOperationValueRequest
        {
            Value = "on"
        }.Serialize();

        // Act
        var broker = await PostBroker();
        var home = await PostHome();
        await PutBrokerForHome(broker, home);
        var deviceId = await PostDevice(home);
        var operationId = await PostBooleanOperation(deviceId);

        await AuthorizeClientAsUser(client);
        var response = await client.PutAsync($"{_baseOperationsPath}/{operationId}/action", putOperation);

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }

    [Fact]
    public async Task OwnerCanPutOperationAndFiresEvents()
    {
        // Arrange
        var client = Factory.CreateClient();

        var putOperation = new PutOperationValueRequest
        {
            Value = "on"
        }.Serialize();

        var testHarrness = Factory.Server.Services.GetService<ITestHarness>()!;

        // Act
        var broker = await PostBroker();
        var home = await PostHome();
        await PutBrokerForHome(broker, home);
        var deviceId = await PostDevice(home);
        var operationId = await PostBooleanOperation(deviceId);
   
        await AuthorizeClientAsUser(client); 
        await testHarrness.Start();
        var response = await client.PutAsync($"{_baseOperationsPath}/{operationId}/action", putOperation);

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.True(testHarrness.Consumed.Select<PublishMessageRequest>().Any());
        Assert.True(testHarrness.Consumed.Select<MessageProcessedByOperationEvent>().Any());
    }
}
