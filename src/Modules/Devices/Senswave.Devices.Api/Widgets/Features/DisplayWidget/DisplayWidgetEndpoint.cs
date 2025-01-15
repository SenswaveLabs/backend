using Senswave.Devices.Application.Widgets.Features.DisplayWidget;

namespace Senswave.Devices.Api.Widgets.Features.DisplayWidget;

internal sealed class DisplayWidgetEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app)
    {
        app.MapGet("devices/widgets/{widgetId:guid}/display", DisplayWidget)
            .WithTags(DevicesModule.WidgetsTag)
            .Produces<DisplayWidgetDto>(200)
            .ProducesProblem(401)
            .Produces<ErrorProblemDetails>(404)
            .Produces<ErrorProblemDetails>(400);
    }

    [Authorize(AuthenticationSchemes = "Identity.Bearer")]
    private async Task<IResult> DisplayWidget([FromRoute] Guid widgetId, IMediator mediator, IRequestContext context)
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
}

