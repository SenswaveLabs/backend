namespace Senswave.Devices.Api.Widgets.Features.UpdateWidget;

internal sealed class UpdateWidgetEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app)
    {
        app.MapPatch("devices/widgets/{widgetId:guid}", UpdateWidget)
            .MapToApiVersion(1)
            .WithTags(DevicesModule.WidgetsTag)
            .WithGroupName(DevicesModule.GroupName)
            .Produces(204)
            .ProducesProblem(401)
            .Produces<ErrorProblemDetails>(400)
            .Produces<ErrorProblemDetails>(403)
            .Produces<ErrorProblemDetails>(404)
            .Produces<ErrorProblemDetails>(409);
    }

    [Authorize(AuthenticationSchemes = "Identity.Bearer")]
    private async Task<IResult> UpdateWidget([FromRoute] Guid widgetId, [FromBody] UpdateWidgetRequest request, IMediator mediator, IRequestContext context)
    {
        var command = request.ToCommand(context.UserId, widgetId);
        var result = await mediator.Send(command);

        if (result.IsFailure)
            return result.ToResultsDetails();

        return Results.NoContent();
    }
}
