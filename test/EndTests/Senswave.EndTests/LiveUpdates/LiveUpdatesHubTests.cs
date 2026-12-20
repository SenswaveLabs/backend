using Microsoft.AspNetCore.SignalR.Client;
using Senswave.TestInfrastructure.Helpers;
using Senswave.TestInfrastructure.LiveUpdates;
using Senswave.TestInfrastructure.TestEnvironments.Base;

namespace Senswave.EndTests.LiveUpdates;

[Collection(LiveUpdatesTestDefaults.Collection)]
[Trait("Collection", "EndTest")]
public class LiveUpdatesHubTests(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    public static List<object[]> ValidHomeSharingTypes => HomePriviliges;

    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        Exception? ex = null;
        var client = CreateUnauthorizedClient();
        var connection = await client.ToSignalR(CreateHandler(), useAuthorization: false);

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
    public async Task AutorizedUserCanConnect()
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        var connection = await client.ToSignalR(CreateHandler());

        // Act
        await connection.StartAsync();

        // Assert
        Assert.Equal(HubConnectionState.Connected, connection.State);
    }

    [Fact]
    public async Task UserCanInitializeUpdatesByHomeReferenceId()
    {
        // Arrange
        var initialized = false;
        var homeId = await PostHome();

        var client = CreateUnauthorizedClient();
        var connection = await client.ToSignalR(CreateHandler());
        connection.On("Initialized", () =>
        {
            initialized = true;
        });

        // Act
        await connection.StartAsync();
        await connection.InvokeAsync("Initialize", homeId.ToString());
        await Wait.Until(() => initialized, "Initialized");

        // Assert
        Assert.Equal(HubConnectionState.Connected, connection.State);
        Assert.True(initialized);
    }

    [Fact]
    public async Task IntruderCanNotInitializeByHomeReferenceId()
    {
        // Arrange
        var noAccessToHome = false;
        var homeId = await PostHome();

        var client = CreateUnauthorizedClient();
        await AuthorizeClientAsAdmin(client);
        var connection = await client.ToSignalR(CreateHandler(), useAdmin: true);

        connection.On("Initialized", () =>
        {
            Assert.Fail("Initialized live update for intrueder.");
        });

        connection.On<string>("FailedToInitialize", (message) =>
        {
            noAccessToHome = true;
        });

        // Act
        await connection.StartAsync();
        await connection.InvokeAsync("Initialize", homeId.ToString());
        await Wait.Until(() => noAccessToHome, "FailedToInitialize");

        // Assert
        Assert.Equal(HubConnectionState.Connected, connection.State);
        Assert.True(noAccessToHome);
    }

    [Theory]
    [MemberData(nameof(ValidHomeSharingTypes))]
    public async Task FriendCanInitializeHomeLiveUpdate(string sharingType)
    {
        // Arrange
        var initialized = false;
        var homeId = await PostHome();
        await PrepareHomeSharingForAdmin(homeId, sharingType);

        var client = CreateUnauthorizedClient();
        var connection = await client.ToSignalR(CreateHandler(), useAdmin: true);
        connection.On("Initialized", () =>
        {
            initialized = true;
        });

        // Act
        await connection.StartAsync();
        await connection.InvokeAsync("Initialize", homeId.ToString());
        await Wait.Until(() => initialized, "Initialized");

        // Assert
        Assert.Equal(HubConnectionState.Connected, connection.State);
        Assert.True(initialized);
    }

    [Fact]
    public async Task InvalidHomeReferenceId_ReturnsFailedToInitialize()
    {
        // Arrange
        string? failureReason = null;
        var client = CreateUnauthorizedClient();
        var connection = await client.ToSignalR(CreateHandler());

        connection.On<string>("FailedToInitialize", (message) =>
        {
            failureReason = message;
        });

        // Act
        await connection.StartAsync();
        await connection.InvokeAsync("Initialize", "not-a-guid");
        await Wait.Until(() => failureReason is not null, "FailedToInitialize");

        // Assert
        Assert.Equal(HubConnectionState.Connected, connection.State);
        Assert.NotNull(failureReason);
        Assert.Equal("Invalid home reference ID.", failureReason);
    }

    [Fact]
    public async Task ReinitializeSameHome_IsIdempotentAndSucceeds()
    {
        // Arrange
        var initCount = 0;
        var homeId = await PostHome();

        var client = CreateUnauthorizedClient();
        var connection = await client.ToSignalR(CreateHandler());
        connection.On("Initialized", () =>
        {
            initCount++;
        });

        // Act
        await connection.StartAsync();
        await connection.InvokeAsync("Initialize", homeId.ToString());
        await Wait.Until(() => initCount == 1, "first Initialized");

        await connection.InvokeAsync("Initialize", homeId.ToString());
        await Wait.Until(() => initCount == 2, "second Initialized");

        // Assert
        Assert.Equal(HubConnectionState.Connected, connection.State);
        Assert.Equal(2, initCount);
    }
}
