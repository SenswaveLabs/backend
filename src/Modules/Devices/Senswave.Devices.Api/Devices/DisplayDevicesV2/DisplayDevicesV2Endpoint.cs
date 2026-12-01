using Senswave.Devices.Application.Devices.Features.DisplayDevicesV2;

namespace Senswave.Devices.Api.Devices.DisplayDevicesV2;

internal sealed class DisplayDevicesV2Endpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app)
    {
        app.MapGet("devices/display", DisplayDevicesV2)
            .MapToApiVersion(2)
            .WithTags(DevicesModule.DevicesTag)
            .WithGroupName(DevicesModule.GroupName)
            .Produces<DisplayDevicesV2Response>(200)
            .Produces(401)
            .Produces<ErrorProblemDetails>(404)
            .Produces<ErrorProblemDetails>(400);
    }

    [Authorize(AuthenticationSchemes = "Identity.Bearer")]
    private async Task<IResult> DisplayDevicesV2(
        [FromQuery] Guid? homeId,
        [FromQuery] int? page,
        [FromQuery] int? size,
        [FromQuery] Guid? roomId,
        IMediator mediator,
        IRequestContext context)
    {
        var query = new DisplayDevicesV2Query
        {
            UserId = context.UserId,
            HomeReferenceId = homeId ?? Guid.Empty,
            RoomId = roomId,
            Page = page ?? 1,
            Size = size ?? 10
        };

        var result = await mediator.Send(query);

        if (result.IsFailure)
            return result.ToResultsDetails();

        var response = result.ToResponse();
        return Results.Ok(response);
    }
}
