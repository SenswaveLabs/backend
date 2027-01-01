using Senswave.Devices.Application.Operations.Features.GetOperationV2;

namespace Senswave.Devices.Api.Operations.GetOperationV2;

internal sealed class GetOperationV2Endpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app)
    {
        app.MapGet("devices/operations/{operationId:guid}", GetOperationV2)
            .MapToApiVersion(2)
            .WithTags(DevicesModule.OperationsTag)
            .WithGroupName(DevicesModule.GroupName)
            .Produces<GetOperationV2Response>(200)
            .ProducesProblem(401)
            .Produces<ErrorProblemDetails>(404)
            .Produces<ErrorProblemDetails>(400);
    }

    [Authorize(AuthenticationSchemes = "Identity.Bearer")]
    private async Task<IResult> GetOperationV2([FromRoute] Guid operationId, IMediator mediator, IRequestContext context)
    {
        var query = new GetOperationV2Query
        {
            OperationId = operationId,
            UserId = context.UserId
        };

        var result = await mediator.Send(query);

        if (result.IsFailure)
            return result.ToResultsDetails();

        var response = result.ToOperationV2Response();
        return Results.Ok(response);
    }
}
