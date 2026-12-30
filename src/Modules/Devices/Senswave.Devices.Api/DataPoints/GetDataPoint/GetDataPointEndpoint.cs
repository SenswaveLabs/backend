using Senswave.Devices.Application.DataPoints.Features.GetDataPoint;

namespace Senswave.Devices.Api.DataPoints.GetDataPoint;

internal sealed class GetDataPointEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app)
    {
        app.MapGet("devices/datapoints/{dataPointId:guid}", GetDataPoint)
            .MapToApiVersion(1)
            .WithTags(DevicesModule.DataPointsTag)
            .WithGroupName(DevicesModule.GroupName)
            .Produces<GetDataPointResponse>(200)
            .ProducesProblem(401)
            .Produces<ErrorProblemDetails>(403)
            .Produces<ErrorProblemDetails>(404)
            .Produces<ErrorProblemDetails>(400);
    }

    [Authorize(AuthenticationSchemes = "Identity.Bearer")]
    private async Task<IResult> GetDataPoint([FromRoute] Guid dataPointId, IMediator mediator, IRequestContext context)
    {
        var query = new GetDataPointQuery
        {
            DataPointId = dataPointId,
            UserId = context.UserId
        };

        var result = await mediator.Send(query);

        if (result.IsFailure)
            return result.ToResultsDetails();

        var response = result.ToDataPointResponse();
        return Results.Ok(response);
    }
}
