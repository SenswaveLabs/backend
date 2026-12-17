using Senswave.Devices.Application.Operations.Features.GetDataPoints;

namespace Senswave.Devices.Api.Operations.GetDataPoints;

internal sealed class GetDataPointsEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app)
    {
        app.MapGet("devices/{deviceId:guid}/datapoints", GetDataPoints)
            .MapToApiVersion(1)
            .WithDescription("Returns the data points (subscriptions) of the device's home data source, and whether each is free, used by this device or used by another device.")
            .WithTags(DevicesModule.OperationsTag)
            .WithGroupName(DevicesModule.GroupName)
            .Produces<GetDataPointsResponse>(200)
            .ProducesProblem(401)
            .Produces<ErrorProblemDetails>(404)
            .Produces<ErrorProblemDetails>(400);
    }

    [Authorize(AuthenticationSchemes = "Identity.Bearer")]
    private async Task<IResult> GetDataPoints([FromRoute] Guid deviceId, IMediator mediator, IRequestContext context)
    {
        var query = new GetDataPointsQuery
        {
            UserId = context.UserId,
            DeviceId = deviceId
        };

        var result = await mediator.Send(query);

        if (result.IsFailure)
            return result.ToResultsDetails();

        var response = result.ToResponse();
        return Results.Ok(response);
    }
}
