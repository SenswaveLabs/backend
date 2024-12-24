using MassTransit;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;
using Senswave.Abstractions.Contexts;
using Senswave.Integration.Devices.Devices;
using Senswave.Integration.Homes.Home;
using Senswave.LiveUpdates.Api.Extensions;
using Senswave.LiveUpdates.Api.Hubs;
using SignalRSwaggerGen.Attributes;

[SignalRHub]
[Authorize(AuthenticationSchemes = "Identity.Bearer")]
public class LiveUpdatesHub(
    IRequestContext requestContext,
    IRequestClient<HomeRequest> homeRequestCLient,
    IRequestClient<DevicesRequest> devicesRequestClient,
    ILogger<LiveUpdatesHub> logger)
    : Hub<ILiveUpdatesHub>
{
    public override async Task OnConnectedAsync()
    {
        logger.LogInformation("[User: {user}][ConnectionId: {connnectionId}] User connected to live update hub.",
            requestContext.SessionUserId,
            Context.ConnectionId);

        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        logger.LogInformation("[User: {userId}] User disconnected to live update hub with {connnectionId}.",
            requestContext.SessionUserId,
            Context.ConnectionId);

        if (exception != null)
        {
            logger.LogError("[User: {userId}] User disconnected to live update hub with {connnectionId}.",
                requestContext.SessionUserId,
                Context.ConnectionId);
        }

        await base.OnDisconnectedAsync(exception);
    }

    public async Task Initialize(string homeReferenceId)
    {
        if (!Guid.TryParse(homeReferenceId, out var homeId))
        {
            logger.LogWarning("[User: {userId}] Argument is not valid home guid: {homeReferenceId}",
                requestContext.SessionUserId,
                homeReferenceId);

            return;
        }

        try
        {
            var message = new HomeRequest
            {
                HomeId = homeId
            };

            var homeResponse = await homeRequestCLient.GetResponse<HomeResponse>(message, Context.ConnectionAborted);

            if (homeResponse.Message.IsFailure)
            {
                logger.LogWarning("[User: {userId}][Home: {homeId}] Home not found.",
                    requestContext.SessionUserId,
                    homeId);

                await Clients.Caller.FailedToInitialize("No access to home.");
                return;
            }

            if (homeResponse.Message.OwnerId != requestContext.SessionUserId && !homeResponse.Message.AllowedUsers.Contains(requestContext.SessionUserId))
            {
                logger.LogWarning("[User: {userId}][Home: {homeId}] User is not allowed to access home.",
                    requestContext.SessionUserId,
                    homeId);

                await Clients.Caller.FailedToInitialize("No access to home.");
                return;
            }

            var devicesRequest = new DevicesRequest
            {
                UserId = requestContext.SessionUserId,
                HomeId = homeId,
            };

            var devicesResponse = await devicesRequestClient.GetResponse<DevicesResponse>(devicesRequest, Context.ConnectionAborted);

            if (devicesResponse.Message.IsSuccess)
            {
                logger.LogInformation("[User: {userId}][Home: {homeId}] Adding user to devices groups.",
                    requestContext.SessionUserId,
                    homeId);

                foreach (var device in devicesResponse.Message.Devices)
                {
                    var groupName = device.ToDevicesGroupName();
                    await Groups.AddToGroupAsync(Context.ConnectionId, groupName, Context.ConnectionAborted);
                }
            }

            if (homeResponse.Message.DataSourceId.HasValue)
            {
                logger.LogInformation("[User: {userId}][Home: {homeId}] Adding user to data sources groups.",
                    requestContext.SessionUserId,
                    homeId);

                var dataSourceGroupName = homeResponse.Message.DataSourceId.Value.ToDataSourcesGroupName();
                await Groups.AddToGroupAsync(Context.ConnectionId, dataSourceGroupName, Context.ConnectionAborted);
            }

            await Clients.Caller.Initialized();

            logger.LogInformation("[User: {userId}][Home: {homeId}] Initialized live update.",
                requestContext.SessionUserId,
                homeId);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[User: {userId}][Home: {homeId}] Failed to initialize live update.",
                requestContext.SessionUserId,
                homeId);
        }
    }
}