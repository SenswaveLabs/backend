using MassTransit;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;
using Senswave.Abstractions.Contexts;
using Senswave.Integration.Homes.Access;
using Senswave.Integration.Homes.AccessGranted;
using SignalRSwaggerGen.Attributes;

namespace Senswave.LiveUpdates.Api.Operations.Hub;


[Authorize(AuthenticationSchemes = "Identity.Bearer")]

[SignalRHub]
public class OperationvValueNotificationHub(IRequestContext requestContext,
    IRequestClient<HomeAccessRequest> requestClient,
    ILogger<OperationvValueNotificationHub> logger)
    : Hub<IOperationValueNotificationClient>
{
    public override async Task OnConnectedAsync()
    {
        logger.LogInformation("User {user} connected with {connnectionId}.", requestContext.SessionUserId, Context.ConnectionId);

        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        logger.LogInformation("User {user} disconnected with {connnectionId}.", requestContext.SessionUserId, Context.ConnectionId);

        await base.OnDisconnectedAsync(exception);
    }

    public async Task ObserveOperationValueNotificationForHome(string home)
    {
        if (!Guid.TryParse(home, out var homeId))
        {
            logger.LogWarning("Invalid home id {homeId} for user {user}", home, requestContext.UserId);
            return;
        }

        var request = new HomeAccessRequest
        {
            HomeId = homeId,
            UserId = requestContext.SessionUserId
        };

        var response = await requestClient.GetResponse<HomeAccessResponse>(request);

        if (!response.Message.IsGranted)
        {
            logger.LogWarning("Access not granted for user {user} to home {home}", homeId, requestContext.UserId);
            await Clients.Caller.AccessNotGrantedToHome(homeId, "User has invalid access rights.");
            return;
        }

        await Groups.AddToGroupAsync(Context.ConnectionId, homeId.ToString(), Context.ConnectionAborted);
        logger.LogWarning("Access granted for user {user} to home {home}", homeId, requestContext.UserId);
    }
}
