using Senswave.Devices.Api.Dashboards.DisplayDashboards;
using Senswave.Devices.Application.Dashboards.Features.DisplayDashboardsV2;

namespace Senswave.Devices.Api.Dashboards.DisplayDashboardsV2;

internal sealed class DisplayDashboardsV2Endpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app)
    {
        app.MapGet("devices/dashboards/display", DisplayDashboards)
            .MapToApiVersion(2)
            .WithTags(DevicesModule.DashboardsTag)
            .WithGroupName(DevicesModule.GroupName)
            .Produces<DisplayDashboardsResponse>(200)
            .Produces<ErrorProblemDetails>(400)
            .Produces<ErrorProblemDetails>(404);
    }

    [Authorize(AuthenticationSchemes = "Identity.Bearer")]
    private static async Task<IResult> DisplayDashboards([FromQuery] Guid deviceId, IMediator mediator, IRequestContext context)
    {
        var result = await mediator.Send(new DisplayDashboardsV2Query { UserId = context.UserId, DeviceId = deviceId });

        if (result.IsFailure)
            return result.ToResultsDetails();

        var response = result.ToResponse();
        return Results.Ok(response);
    }
}
