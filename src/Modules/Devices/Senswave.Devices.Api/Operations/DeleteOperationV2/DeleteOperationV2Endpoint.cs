using Senswave.Devices.Application.Operations.Features.DeleteOperationV2;

namespace Senswave.Devices.Api.Operations.DeleteOperationV2;

internal sealed class DeleteOperationV2Endpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app)
    {
        app.MapDelete("devices/operations/{operationId:guid}", DeleteOperationV2)
            .MapToApiVersion(2)
            .WithTags(DevicesModule.OperationsTag)
            .WithGroupName(DevicesModule.GroupName)
            .Produces(204)
            .Produces(401)
            .Produces<ErrorProblemDetails>(400)
            .Produces<ErrorProblemDetails>(404);
    }

    [Authorize(AuthenticationSchemes = "Identity.Bearer")]
    private async Task<IResult> DeleteOperationV2([FromRoute] Guid operationId, IMediator mediator, IRequestContext context)
    {
        var command = new DeleteOperationV2Command
        {
            OperationId = operationId,
            UserId = context.UserId
        };

        var result = await mediator.Send(command);

        if (result.IsFailure)
            return result.ToResultsDetails();

        return Results.NoContent();
    }
}
