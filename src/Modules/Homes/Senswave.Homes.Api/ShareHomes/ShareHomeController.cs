using Senswave.Homes.Api.ShareHomes.Extensions;
using Senswave.Homes.Api.ShareHomes.Features.AcceptHomeSharingInvitation;
using Senswave.Homes.Api.ShareHomes.Features.DeleteHomeSharing;
using Senswave.Homes.Api.ShareHomes.Features.PostHomeInvitation;
using Senswave.Homes.Application.ShareHomes.Features.AcceptHomeInvitation;
using Senswave.Homes.Application.ShareHomes.Features.DeleteHomeSharing;
using Senswave.Homes.Application.ShareHomes.Features.HomeSharings;

namespace Senswave.Homes.Api.ShareHomes;

[ApiController]
[Route("api/homes/homes/sharings")]
[Authorize(AuthenticationSchemes = "Identity.Bearer")]
public class ShareHomeController(IMediator mediator, IRequestContext context)
{
    [HttpPost]
    [ProducesResponseType(typeof(PasswordDto), 201)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    [ProducesResponseType(typeof(ProblemDetails), 409)]
    public async Task<IResult> PostHomeInvitation([FromBody] HomeInvitationDto homeInvitationDto)
    {
        var command = homeInvitationDto.ToCommand(context.SessionUserId);

        var result = await mediator.Send(command);

        if (result.IsFailure)
            return result.ToResultsDetails();

        var response = new PasswordDto
        {
            Password = result.Data.Password,
            CreatedUtc = result.Data.CreatedAtUtc,
            InvitationId = result.Data.Id
        };

        return Results.Created($"/{result.Data}", response);
    }

    [HttpGet("{homeId:guid}")]
    [ProducesResponseType(typeof(IList<HomeSharingsModel>), 200)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    public async Task<IResult> HomeSharings([FromRoute] Guid homeId)
    {
        var query = new HomeSharingsQuery
        {
            HomeId = homeId,
            UserId = context.SessionUserId
        };

        var results = await mediator.Send(query);

        if (results.IsFailure)
            return results.ToResultsDetails();

        var response = results.Data
            .ToResponse();

        return Results.Ok(response);
    }

    [HttpPut]
    [ProducesResponseType(204)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    public async Task<IResult> AcceptInvitation([FromBody] AcceptInvitationDto passwordDto)
    {
        var command = new AcceptHomeInvitationCommand
        {
            UserId = context.SessionUserId,
            Password = passwordDto.Password
        };

        var results = await mediator.Send(command);

        if (results.IsFailure)
            return results.ToResultsDetails();

        return Results.NoContent();
    }

    [HttpDelete("{homeSharingId:guid}")]
    [ProducesResponseType(typeof(HomeSharingDeletedDto), 200)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    public async Task<IResult> DeleteHomeSharing([FromRoute] Guid homeSharingId)
    {
        var command = new DeleteHomeSharingCommand
        {
            HomeSharingId = homeSharingId,
            UserId = context.SessionUserId
        };

        var results = await mediator.Send(command);

        if (results.IsFailure)
            return results.ToResultsDetails();

        var response = new HomeSharingDeletedDto { HomeSharingId = results.Data };

        return Results.Ok(response);
    }
}
