using Senswave.Devices.Application.Devices.Features.GetDevices;

namespace Senswave.Devices.Api.Devices.GetDevices;

internal sealed class GetDevicesEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app)
    {
        app.MapGet("devices", GetDevices)
            .MapToApiVersion(1)
            .WithTags(DevicesModule.DevicesTag)
            .WithGroupName(DevicesModule.GroupName)
            .Produces<GetDevicesResponse>(200)
            .Produces(401)
            .Produces<ErrorProblemDetails>(400)
            .Produces<ErrorProblemDetails>(404);
    }

    [Authorize(AuthenticationSchemes = "Identity.Bearer")]
    private async Task<IResult> GetDevices(
        [FromQuery] Guid homeId,
        [FromQuery] Guid? roomId,
        [FromQuery] int? page,
        [FromQuery] int? size,
        IMediator mediator,
        IRequestContext context)
    {
        var result = await mediator.Send(new GetDevicesQuery
        {
            UserId = context.UserId,
            HomeId = homeId,
            RoomId = roomId,
            Page = page ?? 1,
            Size = size ?? 10
        });

        return result.IsFailure
            ? result.ToResultsDetails()
            : Results.Ok(result.ToResponse());
    }
}
