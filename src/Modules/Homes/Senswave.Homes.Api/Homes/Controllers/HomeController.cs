using Microsoft.AspNetCore.Http.HttpResults;
using Senswave.Homes.Api.Homes.Extensions;
using Senswave.Homes.Api.Homes.Features.AcceptHomeSharingInvitation;
using Senswave.Homes.Api.Homes.Features.DeleteHome;
using Senswave.Homes.Api.Homes.Features.DeleteHomeSharing;
using Senswave.Homes.Api.Homes.Features.GetHome;
using Senswave.Homes.Api.Homes.Features.GetHomes;
using Senswave.Homes.Api.Homes.Features.PatchHome;
using Senswave.Homes.Api.Homes.Features.PostHome;
using Senswave.Homes.Api.Homes.Features.PostHomeInvitation;
using Senswave.Homes.Api.Homes.Features.PutHomeBroker;
using Senswave.Homes.Api.Homes.Features.Shared;
using Senswave.Homes.Application.Homes.Features.AcceptHomeInvitation;
using Senswave.Homes.Application.Homes.Features.DeleteHome;
using Senswave.Homes.Application.Homes.Features.DeleteHomeSharing;
using Senswave.Homes.Application.Homes.Features.GetHome;
using Senswave.Homes.Application.Homes.Features.GetHomes;
using Senswave.Homes.Application.Homes.Features.GetHomeSharing;
using Senswave.Shared.Resulting;

namespace Senswave.Homes.Api.Homes.Controllers;

[ApiController]
[Route("api/homes")]
[Authorize(AuthenticationSchemes = "Identity.Bearer")]
public class HomeController(IMediator mediator, IRequestContext context)
{

    [HttpGet("homes")]
    [ProducesResponseType(typeof(HomeListDto), 200)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    public async Task<IResult> GetUserHomes([FromQuery] int page = 1, [FromQuery] int size = 5)
    {
        var query = new GetHomesQuery
        {
            Page = page,
            Size = size,
            UserId = context.SessionUserId
        };

        var result = await mediator.Send(query);

        if (result.IsFailure)
            return result.ToResultsDetails();

        var data = new HomeListDto
        {
            Items = result.Data
            .Select(x => x.ToListItemDto(context.SessionUserId))
            .ToList()
        };

        return Results.Ok(data);
    }

    [HttpGet("homes/{homeId:guid}")]
    [ProducesResponseType(typeof(HomeDto), 200)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    public async Task<IResult> GetHome([FromRoute] Guid homeId)
    {
        var query = new GetHomeQuery
        {
            UserId = context.SessionUserId,
            HomeId = homeId
        };

        var result = await mediator.Send(query);

        if (result.IsFailure)
        {
            return result.ToResultsDetails();
        }

        var response = result.Data.ToDto();

        return Results.Ok(response);
    }

    [HttpPost("homes")]
    [ProducesResponseType(201)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    [ProducesResponseType(typeof(ProblemDetails), 409)]
    public async Task<IResult> PostHome([FromBody] PostHomeDto request)
    {
        var command = request.ToCommand(context.SessionUserId);

        var result = await mediator.Send(command);

        if (result.IsFailure)
        {
            return result.ToResultsDetails();
        }

        var response = new HomeCreatedDto
        {
            Id = result.Data.Id
        };

        return Results.Created($"/{result.Data.Id}", response);
    }

    [HttpDelete("homes/{homeId:guid}")]
    [ProducesResponseType(typeof(HomeDeletedDto), 200)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    public async Task<IResult> DeleteHome([FromRoute] Guid homeId)
    {
        var command = new DeleteHomeCommand
        {
            UserId = context.SessionUserId,
            HomeId = homeId
        };

        var result = await mediator.Send(command);

        if (result.IsFailure)
            return result.ToResultsDetails();

        var response = new HomeDeletedDto
        {
            HomeId = homeId
        };

        return Results.Ok(response);
    }

    [HttpPatch("homes/{homeId:guid}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    public async Task<IResult> PatchHomeDetails([FromRoute] Guid homeId, [FromBody] PatchHomeDto patchHomeDto)
    {
        var command = patchHomeDto.ToCommand(context.SessionUserId, homeId);

        var result = await mediator.Send(command);

        if (result.IsFailure)
        {
            return result.ToResultsDetails();
        }

        return Results.NoContent();
    }

    [HttpPut("homes/{homeId:guid}/broker")]
    [ProducesResponseType(204)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    public async Task<IResult> PutHomeBroker([FromRoute] Guid homeId, [FromBody] PutHomeBrokerRequest putHomeBrokerDto)
    {
        var command = putHomeBrokerDto.ToCommand(context.SessionUserId, homeId);

        var result = await mediator.Send(command);

        if (result.IsFailure)
        {
            return result.ToResultsDetails();
        }

        return Results.NoContent();
    }

    [HttpPut("homes/{homeId:guid}/location")]
    [ProducesResponseType(204)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    public async Task<IResult> PutHomeLocation([FromRoute] Guid homeId, [FromBody] LocationDto location)
    {
        var command = location.ToPutHomeLocationCommand(context.SessionUserId, homeId);

        var result = await mediator.Send(command);

        if (result.IsFailure)
            return result.ToResultsDetails();

        return Results.NoContent();
    }

    [HttpPost("homes/{homeId:guid}/invitation")]
    [ProducesResponseType(typeof(PasswordDto), 201)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    [ProducesResponseType(typeof(ProblemDetails), 409)]
    public async Task<IResult> PostHomeInvitation([FromRoute] Guid homeId,
        [FromBody] HomeInvitationDto homeInvitationDto)
    {
        var command = homeInvitationDto.ToCommand(context.SessionUserId, homeId);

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

    [HttpGet("homes/sharings/{homeId:guid}")]
    [ProducesResponseType(typeof(IList<HomeSharingDto>), 200)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    public async Task<IResult> GetHomeSharing([FromRoute] Guid homeId)
    {
        var query = new GetHomeSharingQuery
        {
            HomeId = homeId,
            UserId = context.SessionUserId
        };

        var results = await mediator.Send(query);

        if (results.IsFailure)
            return results.ToResultsDetails();

        return Results.Ok(results.Data);
    }

    [HttpPut("homes/sharings/accept")]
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

    [HttpDelete("homes/sharings/{homeSharingId:guid}")]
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