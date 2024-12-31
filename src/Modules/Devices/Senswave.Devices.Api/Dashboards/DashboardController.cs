using Senswave.Abstractions.Contexts;
using Senswave.Devices.Api.Dashboards.Features.CreateDashboard;
using Senswave.Devices.Api.Dashboards.Features.DisplayDashboard;
using Senswave.Devices.Api.Dashboards.Features.DisplayDashboards;
using Senswave.Devices.Api.Dashboards.Features.UpdateDashboard;
using Senswave.Devices.Application.Dashboards.Features.DeleteDashboard;
using Senswave.Devices.Application.Dashboards.Features.DisplayDashboard;
using Senswave.Devices.Application.Dashboards.Features.DisplayDashboards;
using Senswave.Shared.Extensions;

namespace Senswave.Devices.Api.Dashboards;

[ApiController]
[Route("api/devices/dashboards")]
[Authorize(AuthenticationSchemes = "Identity.Bearer")]
public class DashboardController(IMediator mediator, IRequestContext context)
{
    [HttpGet]
    [ProducesResponseType(typeof(DisplayDashboardsResponse), 200)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    public async Task<IResult> DisplayDashboards([FromQuery] Guid deviceId)
    {
        var query = new DisplayDashboardsQuery
        {
            UserId = context.UserId,
            DeviceId = deviceId,
        };

        var result = await mediator.Send(query);

        if (result.IsFailure)
            return result.ToResultsDetails();

        var response = result.ToResponse();

        return Results.Ok(response);
    }

    [HttpGet("{dashboardId:guid}")]
    [ProducesResponseType(typeof(DisplayDashboardResponse), 200)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    public async Task<IResult> DisplayDashboard([FromRoute] Guid dashboardId)
    {
        var query = new DisplayDashboardQuery
        {
            UserId = context.UserId,
            DashboardId = dashboardId,
        };

        var result = await mediator.Send(query);

        if (result.IsFailure)
            return result.ToResultsDetails();

        var data = result.ToResponse();

        return Results.Ok(data);
    }

    [HttpPost]
    [ProducesResponseType(typeof(CreateDashboardRequest), 201)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    public async Task<IResult> PostDashboard([FromBody] CreateDashboardRequest request)
    {
        var command = request.ToCommand(context.UserId);

        var result = await mediator.Send(command);

        if (result.IsFailure)
            return result.ToResultsDetails();
        
        var response = result.ToCreatedResponse();

        return Results.Created($"/{result.Data.Id}", response);
    }

    [HttpPatch("{dashboardId:guid}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 409)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    public async Task<IResult> PatchDashboard([FromRoute] Guid dashboardId, [FromBody] UpdateDashboardRequest request)
    {
        var command = request.ToCommand(context.UserId, dashboardId);

        var response = await mediator.Send(command);

        if (response.IsFailure)
            return response.ToResultsDetails();

        return Results.NoContent();
    }

    [HttpDelete("{dashboardId:guid}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    public async Task<IResult> DeleteDashboard([FromRoute] Guid dashboardId)
    {
        var command = new DeleteDashboardCommand
        {
            UserId = context.UserId,
            DashboardId = dashboardId
        };

        var response = await mediator.Send(command);

        if (response.IsFailure)
            return response.ToResultsDetails();

        return Results.NoContent();
    }
}
