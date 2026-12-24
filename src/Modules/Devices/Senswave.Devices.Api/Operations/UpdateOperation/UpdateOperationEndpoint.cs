namespace Senswave.Devices.Api.Operations.UpdateOperation;

internal sealed class UpdateOperationEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app)
    {
        app.MapPatch("devices/operations/{operationId:guid}", UpdateOperation)
            .MapToApiVersion(1)
            .WithTags(DevicesModule.OperationsTag)
            .WithGroupName(DevicesModule.GroupName)
            .Produces(204)
            .ProducesProblem(401)
            .Produces<ErrorProblemDetails>(400)
            .Produces<ErrorProblemDetails>(403)
            .Produces<ErrorProblemDetails>(404)
            .Produces<ErrorProblemDetails>(409);
    }

    [Authorize(AuthenticationSchemes = "Identity.Bearer")]
    private async Task<IResult> UpdateOperation([FromRoute] Guid operationId, [FromBody] UpdateOperationRequest request, IMediator mediator, IRequestContext context)
    {
        var command = request.ToCommand(context.UserId, operationId);
        var result = await mediator.Send(command);

        if (result.IsFailure)
            return result.ToResultsDetails();

        return Results.NoContent();
    }
}
