using Senswave.Homes.Application.Homes.Features.GetHomeIcons;

namespace Senswave.Homes.Api.Homes.Features.GetHomeIcons;

internal sealed class GetHomeIconsEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app)
    {
        app.MapGet("homes/icons", GetIcons)
            .MapToApiVersion(1)
            .WithTags(HomesModule.HomesTag)
            .WithGroupName(HomesModule.GroupName)
            .Produces<IReadOnlyList<HomeIconResponse>>(200)
            .Produces(401);
    }

    [Authorize(AuthenticationSchemes = "Identity.Bearer")]
    private async Task<IResult> GetIcons(IMediator mediator, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetHomeIconsQuery(), cancellationToken);
        return result.IsFailure
            ? result.ToResultsDetails()
            : Results.Ok(result.Data.Select(key => new HomeIconResponse(key, $"icons.homes.{key}")).ToArray());
    }
}
