namespace Senswave.Devices.Api.DataPoints.CreateDataPoint;

internal sealed class CreateDataPointEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app)
    {
        app.MapPost("devices/datapoints", CreateDataPoint)
            .MapToApiVersion(1)
            .WithTags(DevicesModule.DataPointsTag)
            .WithGroupName(DevicesModule.GroupName)
            .Produces<CreateDataPointResponse>(201)
            .ProducesProblem(401)
            .Produces<ErrorProblemDetails>(403)
            .Produces<ErrorProblemDetails>(404)
            .Produces<ErrorProblemDetails>(409)
            .Produces<ErrorProblemDetails>(400);
    }

    [Authorize(AuthenticationSchemes = "Identity.Bearer")]
    private async Task<IResult> CreateDataPoint([FromBody] CreateDataPointRequest request, IMediator mediator, IRequestContext context)
    {
        var command = request.ToCommand(context.UserId);
        var result = await mediator.Send(command);

        if (result.IsFailure)
            return result.ToResultsDetails();

        var response = result.ToCreateDataPointResponse();
        return Results.Created($"/{result.Data}", response);
    }
}
