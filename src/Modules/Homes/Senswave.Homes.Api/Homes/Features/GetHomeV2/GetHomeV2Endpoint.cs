using Senswave.Homes.Application.Homes.Features.GetHomeV2;

namespace Senswave.Homes.Api.Homes.Features.GetHomeV2;

internal sealed class GetHomeV2Endpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app)
    {
        app.MapGet("homes/{homeId:guid}", GetHome)
            .MapToApiVersion(2)
            .WithTags(HomesModule.HomesTag)
            .WithGroupName(HomesModule.GroupName)
            .Produces<GetHomeV2Response>(200)
            .Produces(401)
            .Produces<ErrorProblemDetails>(404)
            .Produces<ErrorProblemDetails>(400);
    }

    [Authorize(AuthenticationSchemes = "Identity.Bearer")]
    private async Task<IResult> GetHome([FromRoute] Guid homeId, IMediator mediator, IRequestContext context)
    {
        var query = new GetHomeV2Query
        {
            UserId = context.UserId,
            HomeId = homeId
        };

        var result = await mediator.Send(query);

        if (result.IsFailure)
            return result.ToResultsDetails();

        return Results.Ok(result.ToHomeV2Response(context.UserId));
    }
}
