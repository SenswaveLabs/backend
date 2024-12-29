using Senswave.Homes.Api.Homes.Extensions;
using Senswave.Homes.Api.Homes.Features.DeleteHome;
using Senswave.Homes.Api.Homes.Features.GetCurrentHome;
using Senswave.Homes.Api.Homes.Features.GetHome;
using Senswave.Homes.Api.Homes.Features.GetHomes;
using Senswave.Homes.Api.Homes.Features.PatchHome;
using Senswave.Homes.Api.Homes.Features.PostHome;
using Senswave.Homes.Api.Homes.Features.PutHomeBroker;
using Senswave.Homes.Application.Homes.Features.DeleteHome;
using Senswave.Homes.Application.Homes.Features.DeleteHomeDataSource;
using Senswave.Homes.Application.Homes.Features.Display;
using Senswave.Homes.Application.Homes.Features.GetCurrentHome;
using Senswave.Homes.Application.Homes.Features.GetHome;
using Senswave.Homes.Application.Homes.Features.GetHomes;
using Senswave.Homes.Application.Homes.Models;

namespace Senswave.Homes.Api.Homes;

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

    [HttpGet("homes/current")]
    [ProducesResponseType(typeof(CurrentHomeDto), 200)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    public async Task<IResult> GetCurrentHome(
        [FromQuery] double? latitude = null,
        [FromQuery] double? longitude = null)
    {
        var query = new GetCurrentHomeQuery
        {
            UserId = context.SessionUserId,
            Latitude = latitude,
            Longitude = longitude
        };

        var result = await mediator.Send(query);

        if (result.IsFailure)
            return result.ToResultsDetails();

        var response = result.Data.ToCurrentHomeDto();

        return Results.Ok(response);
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
            return result.ToResultsDetails();

        var response = result.Data.ToDto();

        return Results.Ok(response);
    }

    [HttpGet("homes/{homeId:guid}/display")]
    [ProducesResponseType(typeof(DisplayHome), 200)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    public async Task<IResult> Display([FromRoute] Guid homeId)
    {
        var query = new DisplayHomeQuery
        {
            UserId = context.SessionUserId,
            HomeId = homeId
        };

        var result = await mediator.Send(query);

        if (result.IsFailure)
            return result.ToResultsDetails();

        var response = result.Data;

        return Results.Ok(response);
    }

    [HttpPost("homes")]
    [ProducesResponseType(201)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    [ProducesResponseType(typeof(ProblemDetails), 409)]
    public async Task<IResult> PostHome([FromBody] CreateHomeRequest request)
    {
        var command = request.ToCommand(context.SessionUserId);

        var result = await mediator.Send(command);

        if (result.IsFailure)
            return result.ToResultsDetails();
        
        var response = new HomeCreatedResponse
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
            return result.ToResultsDetails();
        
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
            return result.ToResultsDetails();

        return Results.NoContent();
    }

    [HttpDelete("homes/{homeId:guid}/broker")]
    [ProducesResponseType(204)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    public async Task<IResult> DeleteHomeBroker([FromRoute] Guid homeId)
    {
        var command = new DeleteHomeDataSourceCommand
        {
            HomeId = homeId,
            UserId = context.SessionUserId
        };

        var result = await mediator.Send(command);

        if (result.IsFailure)
            return result.ToResultsDetails();
        
        return Results.NoContent();
    }
}