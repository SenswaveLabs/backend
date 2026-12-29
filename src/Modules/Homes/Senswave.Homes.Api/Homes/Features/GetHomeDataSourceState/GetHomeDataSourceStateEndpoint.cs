using Senswave.Homes.Application.Homes.Features.GetHomeDataSourceState;

namespace Senswave.Homes.Api.Homes.Features.GetHomeDataSourceState;

internal sealed class GetHomeDataSourceStateEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app)
    {
        app.MapGet("homes/{homeId:guid}/datasource/state", GetState)
            .MapToApiVersion(1)
            .WithTags(HomesModule.HomesTag)
            .WithGroupName(HomesModule.GroupName)
            .Produces<GetHomeDataSourceStateResponse>(200)
            .Produces(401)
            .Produces<ErrorProblemDetails>(404)
            .Produces<ErrorProblemDetails>(400);
    }

    [Authorize(AuthenticationSchemes = "Identity.Bearer")]
    private async Task<IResult> GetState([FromRoute] Guid homeId, IMediator mediator, IRequestContext context)
    {
        var query = new GetHomeDataSourceStateQuery
        {
            UserId = context.UserId,
            HomeId = homeId
        };

        var result = await mediator.Send(query);

        if (result.IsFailure)
            return result.ToResultsDetails();

        return Results.Ok(result.ToStateResponse());
    }
}
