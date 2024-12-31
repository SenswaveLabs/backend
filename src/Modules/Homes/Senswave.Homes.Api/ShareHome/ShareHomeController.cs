using Senswave.Homes.Api.Homes.Features.DeleteHome;
using Senswave.Homes.Api.ShareHome.Features.AcceptHomeInvitation;
using Senswave.Homes.Api.ShareHome.Features.CreateHomeInvitation;
using Senswave.Homes.Api.ShareHome.Features.DeleteHomeSharing;
using Senswave.Homes.Api.ShareHome.Features.GetHomeSharings;
using Senswave.Homes.Application.ShareHomes.Features.GetHomeSharings;

namespace Senswave.Homes.Api.ShareHome;

[ApiController]
[Route("api/homes/homes/sharings")]
[Authorize(AuthenticationSchemes = "Identity.Bearer")]
public class ShareHomeController(IMediator mediator, IRequestContext context)
{
    [HttpPost]
    [ProducesResponseType(typeof(HomeInviatationCreatedResponse), 201)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    [ProducesResponseType(typeof(ProblemDetails), 409)]
    public async Task<IResult> CreateHomeInvitation([FromBody] CreateHomeInvitationRequest request)
    {
        var command = request.ToCommand(context.UserId);

        var result = await mediator.Send(command);

        if (result.IsFailure)
            return result.ToResultsDetails();

        var response = result.ToResponse();

        return Results.Created($"/{result.Data.Id}", response);
    }

    [HttpGet("{homeId:guid}")]
    [ProducesResponseType(typeof(GetHomeShraingsResponse), 200)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    public async Task<IResult> GetHomeSharings([FromRoute] Guid homeId)
    {
        var query = new GetHomeSharingsQuery
        {
            HomeId = homeId,
            UserId = context.UserId
        };

        var results = await mediator.Send(query);

        if (results.IsFailure)
            return results.ToResultsDetails();

        var response = results.ToResponse();

        return Results.Ok(response);
    }

    [HttpPut]
    [ProducesResponseType(204)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    public async Task<IResult> AcceptHomeInvitation([FromBody] AcceptHomeInvitationRequest request)
    {
        var command = request.ToCommand(context.UserId);

        var results = await mediator.Send(command);

        if (results.IsFailure)
            return results.ToResultsDetails();

        return Results.NoContent();
    }

    [HttpDelete("{homeSharingId:guid}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    public async Task<IResult> DeleteHomeSharing([FromRoute] Guid homeSharingId)
    {
        var command = homeSharingId.ToDeleteHomeSharingCommand(context.UserId);

        var results = await mediator.Send(command);

        if (results.IsFailure)
            return results.ToResultsDetails();

        return Results.NoContent();
    }
}
