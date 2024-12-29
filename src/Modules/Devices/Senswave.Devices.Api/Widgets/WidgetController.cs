using Senswave.Abstractions.Contexts;
using Senswave.Devices.Api.Dashboards.Extensions;
using Senswave.Devices.Api.Widgets.Extensions;
using Senswave.Devices.Api.Widgets.Features.Action;
using Senswave.Devices.Api.Widgets.Features.DisplayDtos;
using Senswave.Devices.Api.Widgets.Features.GetWidget;
using Senswave.Devices.Api.Widgets.Features.PatchWidget;
using Senswave.Devices.Api.Widgets.Features.PostWidget;
using Senswave.Devices.Application.Widgets.Features.DeleteWidget;
using Senswave.Devices.Application.Widgets.Features.DisplayWidget;
using Senswave.Devices.Application.Widgets.Features.DisplayWidgets;
using Senswave.Devices.Application.Widgets.Features.GetWidget;
using Senswave.Shared.Extensions;

namespace Senswave.Devices.Api.Widgets;

[ApiController]
[Route("api/devices/widgets")]
[Authorize(AuthenticationSchemes = "Identity.Bearer")]
public class WidgetController(IMediator mediator, IRequestContext context)
{
    [HttpPost("{widgetId:guid}/action")]
    [ProducesResponseType(typeof(DisplayWidgetDto), 200)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    public async Task<IResult> Action([FromBody] WidgetActionDto dto, [FromRoute] Guid widgetId)
    {
        var command = dto.ToCommand(context.SessionUserId, widgetId);

        var result = await mediator.Send(command);

        if (result.IsFailure)
            return result.ToResultsDetails();

        var response = result.Data.ToDto();

        return Results.Ok(response);
    }

    [HttpGet("display")]
    [ProducesResponseType(typeof(DisplayWidgetListDto), 200)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    public async Task<IResult> DisplayWidgets([FromQuery] Guid dashboardId)
    {
        var query = new DisplayWidgetsQuery
        {
            UserId = context.SessionUserId,
            DashboardId = dashboardId
        };

        var result = await mediator.Send(query);

        if (result.IsFailure)
            return result.ToResultsDetails();
        
        var response = result.Data.ToResponse();

        return Results.Ok(response);
    }

    [HttpGet("{widgetId:guid}/display")]
    [ProducesResponseType(typeof(DisplayWidgetDto), 200)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    public async Task<IResult> DisplayWidget([FromRoute] Guid widgetId)
    {
        var query = new DisplayWidgetQuery
        {
            UserId = context.SessionUserId,
            WidgetId = widgetId
        };

        var result = await mediator.Send(query);

        if (result.IsFailure)
            return result.ToResultsDetails();

        var response = result.Data.ToDto();

        return Results.Ok(response);
    }

    [HttpGet("{widgetId:guid}")]
    [ProducesResponseType(typeof(FullWidgetDto), 200)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    public async Task<IResult> GetWidget([FromRoute] Guid widgetId)
    {
        var query = new GetWidgetQuery
        {
            UserId = context.SessionUserId,
            WidgetId = widgetId
        };

        var result = await mediator.Send(query);

        if (result.IsFailure)
        {
            return result.ToResultsDetails();
        }

        var response = result.Data.ToResponse();

        return Results.Ok(response);
    }

    [HttpPost]
    [ProducesResponseType(typeof(WidgetCreatedResponse), 201)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    [ProducesResponseType(typeof(ProblemDetails), 409)]
    public async Task<IResult> PostWidget([FromBody] CreateWidgetRequest dto)
    {
        var request = dto.ToCommand(context.SessionUserId);

        if (request == null)
            return Results.BadRequest();

        var results = await mediator.Send(request);

        if (results.IsFailure)
            return results.ToResultsDetails();

        var response = new WidgetCreatedResponse
        {
            Id = results.Data.Id
        };

        return Results.Created($"/{results.Data.Id}", response);
    }

    [HttpPatch("{widgetId:guid}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    [ProducesResponseType(typeof(ProblemDetails), 409)]
    public async Task<IResult> PatchWidget([FromRoute] Guid widgetId, [FromBody] PatchWidgetDto request)
    {
        var command = request.ToCommand(context.SessionUserId, widgetId);

        var result = await mediator.Send(command);

        if (result.IsFailure)
            return result.ToResultsDetails();

        return Results.NoContent();
    }

    [HttpDelete("{widgetId:guid}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    public async Task<IResult> DeleteWidget([FromRoute] Guid widgetId)
    {
        var command = new DeleteWidgetCommand
        {
            OwnerId = context.SessionUserId,
            WidgetId = widgetId
        };

        var result = await mediator.Send(command);

        if (result.IsFailure)
            return result.ToResultsDetails();

        return Results.NoContent();
    }

}