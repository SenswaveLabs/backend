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
            .Produces<DisplayDashboardsV2Response>(200)
            .Produces<ErrorProblemDetails>(400)
            .Produces<ErrorProblemDetails>(404);
    }

    [Authorize(AuthenticationSchemes = "Identity.Bearer")]
    private static async Task<IResult> DisplayDashboards([FromQuery] Guid deviceId, [FromQuery] int? page, [FromQuery] int? pageSize, IMediator mediator, IRequestContext context)
    {
        var requestedPage = page ?? 1;
        var requestedPageSize = pageSize ?? 20;
        if (requestedPage < 1 || requestedPageSize is < 1 or > 100)
            return Results.BadRequest();

        var result = await mediator.Send(new DisplayDashboardsV2Query { UserId = context.UserId, DeviceId = deviceId, Page = requestedPage, PageSize = requestedPageSize });
        if (result.IsFailure)
            return result.ToResultsDetails();

        var response = result.ToResponse();
        return Results.Ok(response);
    }
}
