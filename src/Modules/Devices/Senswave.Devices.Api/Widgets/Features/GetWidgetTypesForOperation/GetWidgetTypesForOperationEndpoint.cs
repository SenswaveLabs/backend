using Senswave.Devices.Application.Widgets.Features.GetWidgetTypesForOperation;

namespace Senswave.Devices.Api.Widgets.Features.GetWidgetTypesForOperation;

internal sealed class GetWidgetTypesForOperationEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app)
    {
        app.MapGet("devices/widgets/types", GetWidgetTypesForOperation)
            .MapToApiVersion(1)
            .WithDescription("Returns widget types for operation split into available types (widget can be created for operation) and unavailable types with reasons, e.g. operation type not supported or missing range for slider.")
            .WithTags(DevicesModule.WidgetsTag)
            .WithGroupName(DevicesModule.GroupName)
            .Produces<GetWidgetTypesForOperationResponse>(200)
            .ProducesProblem(401)
            .Produces<ErrorProblemDetails>(404)
            .Produces<ErrorProblemDetails>(400);
    }

    [Authorize(AuthenticationSchemes = "Identity.Bearer")]
    private async Task<IResult> GetWidgetTypesForOperation([FromQuery] Guid operationId, IMediator mediator, IRequestContext context)
    {
        var query = new GetWidgetTypesForOperationQuery
        {
            UserId = context.UserId,
            OperationId = operationId
        };

        var result = await mediator.Send(query);

        if (result.IsFailure)
            return result.ToResultsDetails();

        var response = result.ToResponse(operationId);
        return Results.Ok(response);
    }
}
