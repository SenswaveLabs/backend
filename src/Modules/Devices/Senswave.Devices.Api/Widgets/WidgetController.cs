using Senswave.Abstractions.Contexts;
using Senswave.Devices.Api.Widgets.Features.Action;
using Senswave.Devices.Api.Widgets.Features.CreateWidget;
using Senswave.Devices.Api.Widgets.Features.DeleteWidget;
using Senswave.Devices.Api.Widgets.Features.DisplayWidget;
using Senswave.Devices.Api.Widgets.Features.DisplayWidgets;
using Senswave.Devices.Api.Widgets.Features.GetWidget;
using Senswave.Devices.Api.Widgets.Features.UpdateWidget;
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
    public async Task<IResult> Action([FromBody] WidgetActionRequest dto, [FromRoute] Guid widgetId)
    {
        var command = dto.ToCommand(context.UserId, widgetId);

        var result = await mediator.Send(command);

        if (result.IsFailure)
            return result.ToResultsDetails();

        var response = result.ToDto();

        return Results.Ok(response);
    }

    [HttpGet("display")]
    [ProducesResponseType(typeof(DisplayWidgetsResponse), 200)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    public async Task<IResult> DisplayWidgets([FromQuery] Guid dashboardId)
    {
        var query = new DisplayWidgetsQuery
        {
            UserId = context.UserId,
            DashboardId = dashboardId
        };

        var result = await mediator.Send(query);

        if (result.IsFailure)
            return result.ToResultsDetails();
        
        var response = result.ToResponse();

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
            UserId = context.UserId,
            WidgetId = widgetId
        };

        var result = await mediator.Send(query);

        if (result.IsFailure)
            return result.ToResultsDetails();

        var response = result.ToDto();

        return Results.Ok(response);
    }

    [HttpGet("{widgetId:guid}")]
    [ProducesResponseType(typeof(GetWidgetResponse), 200)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    public async Task<IResult> GetWidget([FromRoute] Guid widgetId)
    {
        var query = new GetWidgetQuery
        {
            UserId = context.UserId,
            WidgetId = widgetId
        };

        var result = await mediator.Send(query);

        if (result.IsFailure)
            return result.ToResultsDetails();
        
        var response = result.ToResponse();

        return Results.Ok(response);
    }

    [HttpPost]
    [ProducesResponseType(typeof(WidgetCreatedResponse), 201)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    [ProducesResponseType(typeof(ProblemDetails), 409)]
    public async Task<IResult> CreateWidget([FromBody] CreateWidgetRequest dto)
    {
        var request = dto.ToCommand(context.UserId);

        if (request == null)
            return Results.BadRequest();

        var result = await mediator.Send(request);

        if (result.IsFailure)
            return result.ToResultsDetails();

        var response = result.ToWidgetCreatedResponse();

        return Results.Created($"/{result.Data.Id}", response);
    }

    [HttpPatch("{widgetId:guid}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    [ProducesResponseType(typeof(ProblemDetails), 409)]
    public async Task<IResult> UpdateWidget([FromRoute] Guid widgetId, [FromBody] UpdateWidgetRequest request)
    {
        var command = request.ToCommand(context.UserId, widgetId);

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
        var command = widgetId.ToDeleteWidgetCommand(context.UserId);

        var result = await mediator.Send(command);

        if (result.IsFailure)
            return result.ToResultsDetails();

        return Results.NoContent();
    }
}