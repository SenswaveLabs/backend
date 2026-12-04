using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.SignalR.Client;
using Senswave.Api;
using Senswave.LiveUpdates.EndTests.Extensions;
using Senswave.TestInfrastructure.TestSetup.Models.Homes;
using Senswave.TestInfrastructure.TestEnvironments.Common;
using System.Text.Json;

namespace Senswave.LiveUpdates.EndTests;

/// <summary>
/// Base for live-event end tests: real HTTP calls change state and a real SignalR
/// client asserts which live events arrive.
/// </summary>
public class BaseLiveEventsTest(WebApplicationFactory<Program> factory) : BaseSignalRFeatureTest(factory)
{
    protected const string Owner = "user@gmail.com";
    protected const string Friend = "admin@gmail.com";

    /// <summary>Connects as the owner (user) or the friend (admin), optionally initializing a home scope.</summary>
    protected async Task<(HttpClient Client, HubConnection Connection, LiveUpdatesRecorder Updates)> Connect(
        bool asFriend = false, Guid? homeId = null)
    {
        var client = CreateUnauthorizedClient();
        var connection = await client.ToSignalR(CreateHandler(), useAdmin: asFriend);
        var updates = LiveUpdatesRecorder.Attach(connection);
        var initialized = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        connection.On("Initialized", () => initialized.TrySetResult());
        connection.On<string>("FailedToInitialize", reason => initialized.TrySetException(
            new InvalidOperationException($"Live updates failed to initialize: {reason}")));

        await connection.StartAsync();
        Assert.Equal(HubConnectionState.Connected, connection.State);

        if (homeId is not null)
        {
            await connection.InvokeAsync("Initialize", homeId.Value.ToString());
            await initialized.Task.WaitAsync(TimeSpan.FromSeconds(10));
        }

        return (client, connection, updates);
    }

    protected async Task<Guid> GetHomeSharingId(HttpClient owner, Guid homeId)
    {
        var response = await owner.GetAsync($"{Paths.HomesPath}/sharings?homeId={homeId}");
        Assert.True(response.IsSuccessStatusCode);
        var sharings = JsonSerializer.Deserialize<HomeSharingResponse>(await response.Content.ReadAsStringAsync());
        return Assert.Single(sharings!.Items).SharingId;
    }
}
