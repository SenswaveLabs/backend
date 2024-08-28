using Senswave.Abstractions.Contexts;
using Senswave.Devices.Api.Dashboards.Contracts.GetDashboards;
using Senswave.Devices.Api.Dashboards.Contracts.PatchDashboard;
using Senswave.Devices.Api.Dashboards.Contracts.PostDashboard;
using Senswave.Devices.Api.Dashboards.Contracts.Shared;
using Senswave.Devices.Api.Dashboards.Extensions;
using Senswave.Devices.Api.Dashboards.Features.GetDashboards;
using Senswave.Devices.Application.Dashboards.Features.DeleteDashboard;
using Senswave.Devices.Application.Dashboards.Features.GetDashboard;
using Senswave.Devices.Application.Dashboards.Features.GetDashboards;
using Senswave.Shared.Extensions;

namespace Senswave.Devices.Api.Dashboards.Controllers;

[ApiController]
[Route("api/devices/dashboards")]
[Authorize(AuthenticationSchemes = "Identity.Bearer")]
public class DashboardController(IMediator mediator, IRequestContext context)
{
    [HttpGet]
    [ProducesResponseType(typeof(DashboardListDto), 200)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    public async Task<IResult> GetDashboards([FromQuery] Guid deviceId)
    {
        var query = new GetDashboardsQuery
        {
            UserId = context.SessionUserId,
            DeviceId = deviceId,
        };

        var result = await mediator.Send(query);

        if (result.IsFailure)
            return result.ToResultsDetails();

        var response = new DashboardListDto
        {
            Items = result.Data
            .Select(x => x.ToListDto())
        };

        return Results.Ok(response);
    }

    [HttpGet("{dashboardId:guid}")]
    [ProducesResponseType(typeof(DashboardDTO), 200)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    public async Task<IResult> GetDashboard([FromRoute] Guid dashboardId)
    {
        var query = new GetDashboardQuery
        {
            UserId = context.SessionUserId,
            DashboardId = dashboardId,
        };

        var result = await mediator.Send(query);

        if (result.IsFailure)
            return result.ToResultsDetails();

        var data = result.Data.ToDto();

        return Results.Ok(data);
    }

    [HttpPost]
    [ProducesResponseType(typeof(PostDashboardDto), 201)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    public async Task<IResult> PostDashboard([FromBody] PostDashboardDto request)
    {
        var command = request.ToCommand(context.SessionUserId);

        var result = await mediator.Send(command);

        if (result.IsFailure)
        {
            return result.ToResultsDetails();
        }

        var response = new DashboardCreatedDto
        {
            Id = result.Data.Id
        };

        return Results.Created($"/{result.Data.Id}", response);
    }
    
    [HttpPatch("{dashboardId:guid}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 409)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    public async Task<IResult> PatchDashboard([FromRoute] Guid dashboardId, [FromBody] PatchDashboardDto request)
    {
        var command = request.ToCommand(context.SessionUserId, dashboardId);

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
            OwnerId = context.SessionUserId,
            DashboardId = dashboardId
        };

        var response = await mediator.Send(command);

        if (response.IsFailure)
            return response.ToResultsDetails();

        return Results.NoContent();
    }
}
