using Senswave.Devices.Application.Widgets.Features.GetWidgetValues;

namespace Senswave.Devices.Api.Widgets.Features.GetWidgetValues;

internal sealed class GetWidgetValuesEndpoint : IEndpoint
{
    private const int DefaultPageSize = 1000;

    public void Map(IEndpointRouteBuilder app)
    {
        app.MapGet("devices/widgets/{widgetId:guid}/values", GetWidgetValues)
            .MapToApiVersion(1)
            .WithDescription("Returns the values of a widget, newest first, up to 1000 on a page. fromUtc and toUtc are the times of the oldest and the newest value on the page. Only TimeSeriesGraph widgets are supported.")
            .WithTags(DevicesModule.WidgetsTag)
            .WithGroupName(DevicesModule.GroupName)
            .Produces<GetWidgetValuesResponse>(200)
            .ProducesProblem(401)
            .Produces<ErrorProblemDetails>(404)
            .Produces<ErrorProblemDetails>(400);
    }

    [Authorize(AuthenticationSchemes = "Identity.Bearer")]
    private async Task<IResult> GetWidgetValues(
        [FromRoute] Guid widgetId,
        [FromQuery] int? page,
        [FromQuery] int? pageSize,
        IMediator mediator,
        IRequestContext context)
    {
        var query = new GetWidgetValuesQuery
        {
            UserId = context.UserId,
            WidgetId = widgetId,
            Page = page ?? 1,
            PageSize = pageSize ?? DefaultPageSize
        };

        var result = await mediator.Send(query);

        if (result.IsFailure)
            return result.ToResultsDetails();

        var response = result.ToResponse();
        return Results.Ok(response);
    }
}
