using MassTransit.Testing;
using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Integration.Messaging.ToUser;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestFixtures;

namespace Senswave.LiveUpdates.EndTests.OperationsTests;


[Collection("Base E2E Tests Collection")]
public class OperationvValueNotificatorHubTests(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange

        Exception ex = default!;
        var client = Factory.CreateClient();
        var connection = new HubConnectionBuilder()
            .WithUrl("http://localhost/operation-values-notifications", options =>
            {
                options.HttpMessageHandlerFactory = _ => Factory.Server.CreateHandler();
            })
            .WithAutomaticReconnect()
            .Build();

        // Act
        try
        {
            await connection.StartAsync();
        }
        catch (Exception e)
        {
            ex = e;
        }

        // Assert
        Assert.NotNull(ex);
        Assert.Contains("401", ex.Message);
        Assert.Equal(HubConnectionState.Disconnected, connection.State);
    }

    [Fact]
    public async Task UserCanConnect()
    {
        // Arrange
        var client = Factory.CreateClient();

        await AuthorizeClientAsAdmin(client);

        var header = client.DefaultRequestHeaders.Authorization;

        var connection = new HubConnectionBuilder()
            .WithUrl("http://localhost/operation-values-notifications", options =>
            {
                options.HttpMessageHandlerFactory = _ => Factory.Server.CreateHandler();
                options.AccessTokenProvider = () => Task.FromResult(header!.Parameter);
            })
            .WithAutomaticReconnect()
            .Build();

        // Act

        await connection.StartAsync();

        // Assert
        Assert.Equal(HubConnectionState.Connected, connection.State);
    }

    [Fact]
    public async Task OwnerCanObserveHisHome()
    {
        // Arrange
        var client = Factory.CreateClient();
        await AuthorizeClientAsUser(client);
        var header = client.DefaultRequestHeaders.Authorization;
        var connection = new HubConnectionBuilder()
            .WithUrl("http://localhost/operation-values-notifications", options =>
            {
                options.HttpMessageHandlerFactory = _ => Factory.Server.CreateHandler();
                options.AccessTokenProvider = () => Task.FromResult(header!.Parameter);
            })
            .WithAutomaticReconnect()
            .Build();

        connection.On<Guid, string>("AccessNotGrantedToHome", (homeId, message) =>
        {
            Assert.Fail();
        });

        // Act
        var homeId = await PostHome();
        await connection.StartAsync();
        await connection.InvokeAsync("ObserveOperationValueNotificationForHome", homeId.ToString());
        await Task.Delay(1000);

        // Assert
        Assert.Equal(HubConnectionState.Connected, connection.State);
    }

    [Fact]
    public async Task UserCannotAccessRandomHome()
    {
        // Arrange
        var client = Factory.CreateClient();
        await AuthorizeClientAsAdmin(client);
        var header = client.DefaultRequestHeaders.Authorization;

        var connection = new HubConnectionBuilder()
            .WithUrl("http://localhost/operation-values-notifications", options =>
            {
                options.HttpMessageHandlerFactory = _ => Factory.Server.CreateHandler();
                options.AccessTokenProvider = () => Task.FromResult(header!.Parameter);
            })
            .WithAutomaticReconnect()
            .Build();

        bool received = false;
        var adminHomeId = await PostHome();
        connection.On<Guid, string>("AccessNotGrantedToHome", (homeId, message) =>
        {
            Assert.Equal(adminHomeId, homeId);
            received = true;
        });

        // Act
        await connection.StartAsync();
        await connection.InvokeAsync("ObserveOperationValueNotificationForHome", adminHomeId);
        await Task.Delay(1000);

        // Assert
        Assert.Equal(HubConnectionState.Connected, connection.State);
        Assert.True(received);
    }


    [Fact]
    public async Task OwnerReceivesUpdates()
    {
        // Arrange
        var client = Factory.CreateClient();
        await AuthorizeClientAsUser(client);
        var header = client.DefaultRequestHeaders.Authorization;
        var connection = new HubConnectionBuilder()
            .WithUrl("http://localhost/operation-values-notifications", options =>
            {
                options.HttpMessageHandlerFactory = _ => Factory.Server.CreateHandler();
                options.AccessTokenProvider = () => Task.FromResult(header!.Parameter);
            })
            .WithAutomaticReconnect()
            .Build();

        var testHarness = Factory.Services.GetService<ITestHarness>();

        var receivedInformation = false;
        var receivedMessage = string.Empty;
        var message = "testValue";
        connection.On<Guid, Guid, string>("UpdateOperationValue", (homeId, operationId, message) =>
        {
            receivedInformation = true;
            receivedMessage = message;
        });

        connection.On<Guid, string>("AccessNotGrantedToHome", (homeId, message) =>
        {
            Assert.Fail();
        });

        // Act
        var homeId = await PostHome();
        await connection.StartAsync();
        await connection.InvokeAsync("ObserveOperationValueNotificationForHome", homeId.ToString());
        await Task.Delay(500);
        await testHarness!.Bus.Publish(new MessageProcessedByOperationEvent
        {
            HomeId = homeId,
            OperationId = Guid.NewGuid(),
            OperationValue = message
        });

        await Task.Delay(500);

        // Assert
        Assert.Equal(HubConnectionState.Connected, connection.State);
        Assert.True(receivedInformation);
        Assert.Equal(message, receivedMessage);
    }
}
