namespace Senswave.Automations.Api.Features.DeleteTrigger;

internal sealed class DeleteTriggerEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app)
    {
        app.MapDelete("automations/triggers/{triggerId:guid}", DeleteAutomationTrigger)
            .MapToApiVersion(1)
            .WithTags(AutomationsModule.AutomationsTag)
            .WithGroupName(AutomationsModule.GroupName)
            .Produces(204)
            .Produces(401)
            .Produces<ErrorProblemDetails>(400)
            .Produces<ErrorProblemDetails>(403)
            .Produces<ErrorProblemDetails>(404);
    }

    [Authorize(AuthenticationSchemes = "Identity.Bearer")]
    private async Task<IResult> DeleteAutomationTrigger([FromRoute] Guid triggerId, IMediator mediator, IRequestContext context)
    {
        var command = triggerId.ToDeleteTriggerCommand(context.UserId);
        var result = await mediator.Send(command);

        if (result.IsFailure)
            return result.ToResultsDetails();

        return Results.NoContent();
    }
}
