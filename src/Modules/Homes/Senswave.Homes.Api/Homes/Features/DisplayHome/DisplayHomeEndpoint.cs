using Senswave.Homes.Application.Homes.Features.Display;
using Senswave.Homes.Application.Homes.Models;

namespace Senswave.Homes.Api.Homes.Features.DisplayHome;

internal sealed class DisplayHomeEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app)
    {
        app.MapGet("homes/{homeId:guid}/display", DisplayHome)
            .WithTags(HomesModule.HomesTag)
            .WithGroupName(HomesModule.GroupName)
            .Produces<DisplayHomeModel>(200)
            .Produces(401)
            .Produces<ErrorProblemDetails>(404)
            .Produces<ErrorProblemDetails>(400);
    }

    [Authorize(AuthenticationSchemes = "Identity.Bearer")]
    private async Task<IResult> DisplayHome([FromRoute] Guid homeId, IMediator mediator, IRequestContext context)
    {
        var query = new DisplayHomeQuery
        {
            UserId = context.UserId,
            HomeId = homeId
        };

        var result = await mediator.Send(query);

        if (result.IsFailure)
            return result.ToResultsDetails();

        var response = result.Data;
        return Results.Ok(response);
    }
}

