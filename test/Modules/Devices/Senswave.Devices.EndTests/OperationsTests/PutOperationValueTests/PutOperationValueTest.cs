using MassTransit.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Senswave.DataSources.Domain.Connection.Services;
using Senswave.DataSources.Infrastructure;
using Senswave.Devices.Infrastructure;
using Senswave.Integration.Messaging.ToDevice;
using Senswave.Integration.Messaging.ToUser;
using Senswave.TestInfrastructure.Extensions;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestFixtures;

namespace Senswave.Devices.EndTests.OperationsTests.PutOperationValueTests;


[Collection("Base E2E Tests Collection")]
public class PutOperationValueTest(BaseTestEnvironment factory) : BaseFeatureTest(factory)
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
            Value = "true"
        }.Serialize();

        using var scope = Factory.Server.Services.CreateScope();

        // Act
        var broker = await PostBroker();
        var home = await PostHome();
        await PutBrokerForHome(broker, home);
        var deviceId = await PostDevice(home);
        var operationId = await PostBooleanOperation(deviceId);

        var context = scope.ServiceProvider.GetRequiredService<DataSourceContext>();
        var connectionClients = scope.ServiceProvider.GetRequiredService<IConnectionClientService>();

        var brokerData = await context.Brokers
            .Include(x => x.Subscribtions)
            .FirstOrDefaultAsync(x => x.Id == broker);

        var connectionStatus = await connectionClients
            .AddAndStartConnection(broker, brokerData!.BrokerInfo, "xd", "xd", brokerData!.Subscribtions);

        await AuthorizeClientAsUser(client);
        var response = await client.PutAsync($"{_baseOperationsPath}/{operationId}/action", putOperation);

        // Assert
        Assert.True(connectionStatus.IsSuccess);
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }

    [Fact]
    public async Task OwnerCanPutOperationAndFiresEvents()
    {
        // Arrange
        var client = Factory.CreateClient();

        var putOperation = new PutOperationValueRequest
        {
            Value = "true"
        }.Serialize();

        using var scope = Factory.Server.Services.CreateScope();
        var testHarrness = Factory.Server.Services.GetService<ITestHarness>()!;

        // Act
        var broker = await PostBroker();
        var home = await PostHome();
        await PutBrokerForHome(broker, home);
        var deviceId = await PostDevice(home);
        var operationId = await PostBooleanOperation(deviceId);

        var context = scope.ServiceProvider.GetRequiredService<DataSourceContext>();
        var connectionClients = scope.ServiceProvider.GetRequiredService<IConnectionClientService>();

        var brokerData = await context.Brokers
            .Include(x => x.Subscribtions)
            .FirstOrDefaultAsync(x => x.Id == broker);

        var connectionStatus = await connectionClients
            .AddAndStartConnection(broker, brokerData!.BrokerInfo, "xd", "xd", brokerData!.Subscribtions);

        await AuthorizeClientAsUser(client); 
        await testHarrness.Start();
        var response = await client.PutAsync($"{_baseOperationsPath}/{operationId}/action", putOperation);

        // Assert
        Assert.True(connectionStatus.IsSuccess);
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.True(testHarrness.Consumed.Select<PublishMessageRequest>().Any());
        Assert.True(testHarrness.Consumed.Select<MessageProcessedByOperationEvent>().Any());
    }
}
