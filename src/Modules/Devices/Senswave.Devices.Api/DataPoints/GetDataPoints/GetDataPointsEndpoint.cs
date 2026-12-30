using Senswave.Devices.Application.DataPoints.Features.GetDataPoints;

namespace Senswave.Devices.Api.DataPoints.GetDataPoints;

internal sealed class GetDataPointsEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app)
    {
        app.MapGet("devices/datapoints", GetDataPoints)
            .MapToApiVersion(1)
            .WithTags(DevicesModule.DataPointsTag)
            .WithGroupName(DevicesModule.GroupName)
            .Produces<GetDataPointsResponse>(200)
            .ProducesProblem(401)
            .Produces<ErrorProblemDetails>(403)
            .Produces<ErrorProblemDetails>(404)
            .Produces<ErrorProblemDetails>(400);
    }

    [Authorize(AuthenticationSchemes = "Identity.Bearer")]
    private async Task<IResult> GetDataPoints(
        [FromQuery] Guid homeId,
        [FromQuery] int? page,
        [FromQuery] int? size,
        IMediator mediator,
        IRequestContext context)
    {
        var query = new GetDataPointsQuery
        {
            UserId = context.UserId,
            HomeId = homeId,
            Page = page ?? 1,
            Size = size ?? 10
        };

        var result = await mediator.Send(query);

        if (result.IsFailure)
            return result.ToResultsDetails();

        var response = result.ToDataPointsResponse();
        return Results.Ok(response);
    }
}
