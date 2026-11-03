using Senswave.Homes.Application.Homes.Features.GetHomesV2;

namespace Senswave.Homes.Api.Homes.Features.GetHomesV2;

internal sealed class GetHomesV2Endpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app)
    {
        app.MapGet("homes", GetHomes)
            .MapToApiVersion(2)
            .WithTags(HomesModule.HomesTag)
            .WithGroupName(HomesModule.GroupName)
            .Produces<GetHomesV2Response>(200)
            .Produces(401)
            .Produces<ErrorProblemDetails>(400);
    }

    [Authorize(AuthenticationSchemes = "Identity.Bearer")]
    private async Task<IResult> GetHomes(IMediator mediator, IRequestContext context, [FromQuery] int page = 1, [FromQuery] int size = 10)
    {
        var query = new GetHomesV2Query
        {
            Page = page,
            Size = size,
            UserId = context.UserId
        };

        var result = await mediator.Send(query);

        if (result.IsFailure)
            return result.ToResultsDetails();

        var data = result.ToResponse(context.UserId);
        return Results.Ok(data);
    }
}
