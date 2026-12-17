using Senswave.Devices.Application.Widgets.Features.DeleteWidgetV2;

namespace Senswave.Devices.Api.Widgets.Features.DeleteWidgetV2;

internal sealed class DeleteWidgetV2Endpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app)
    {
        app.MapDelete("devices/widgets/{widgetId:guid}", DeleteWidgetV2)
            .MapToApiVersion(2)
            .WithTags(DevicesModule.WidgetsTag)
            .WithGroupName(DevicesModule.GroupName)
            .Produces(204)
            .Produces(401)
            .Produces<ErrorProblemDetails>(400)
            .Produces<ErrorProblemDetails>(404);
    }

    [Authorize(AuthenticationSchemes = "Identity.Bearer")]
    private async Task<IResult> DeleteWidgetV2([FromRoute] Guid widgetId, IMediator mediator, IRequestContext context)
    {
        var command = new DeleteWidgetV2Command
        {
            WidgetId = widgetId,
            UserId = context.UserId
        };

        var result = await mediator.Send(command);

        if (result.IsFailure)
            return result.ToResultsDetails();

        return Results.NoContent();
    }
}
