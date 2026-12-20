using MassTransit.Testing;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Abstractions.Messaging.Interfaces;
using Senswave.Api;
using Senswave.TestInfrastructure.Helpers;
using Senswave.TestInfrastructure.LiveUpdates;
using Senswave.TestInfrastructure.TestEnvironments.Base;

namespace Senswave.EndTests.LiveUpdates;

public class BaseSignalRFeatureTest(WebApplicationFactory<Program> factory) : BaseFeatureTest(factory)
{
    public async Task<(HttpClient, HubConnection, Guid, Guid, Guid)> InitializeSignalR(bool useAdmin = false)
    {
        // Arrange
        var initialized = false;
        var brokerId = await PostBroker();
        var homeId = await PostHome();
        await PutBrokerForHome(brokerId, homeId);
        var deviceId = await PostDevice(homeId);

        var client = CreateUnauthorizedClient();
        var connection = await client.ToSignalR(CreateHandler(), useAdmin: useAdmin);
        connection.On("Initialized", () =>
        {
            initialized = true;
        });

        // Act
        await connection.StartAsync();
        await connection.InvokeAsync("Initialize", homeId.ToString());
        await Wait.Until(() => initialized, $"live updates of home {homeId} to initialize");

        // Assert
        Assert.Equal(HubConnectionState.Connected, connection.State);

        return (client, connection, brokerId, homeId, deviceId);
    }

    /// <summary>Publishes an integration event on this test host's bus.</summary>
    protected async Task Publish<T>(T message) where T : class
    {
        using var scope = Factory.Services.CreateScope();
        var messageBus = scope.ServiceProvider.GetRequiredService<IPublishMessageBus>();
        await messageBus.Publish(message);
    }

    /// <summary>
    /// Publishes an integration event and waits until its consumer has handled it.
    /// Whatever the consumer sent to SignalR clients is then already written to their connections,
    /// so an event published after it arrives later on the same connection. Tests use this to check
    /// that an event did not arrive without waiting for a fixed time.
    /// </summary>
    protected async Task PublishAndWaitUntilConsumed<T>(T message, Func<T, bool> isThisMessage) where T : class
    {
        await Publish(message);

        var harness = Factory.Services.GetRequiredService<ITestHarness>();
        await Wait.Until(
            () => harness.Consumed.Select<T>(received => isThisMessage(received.Context.Message)).Any(),
            $"{typeof(T).Name} to be consumed");
    }
}
