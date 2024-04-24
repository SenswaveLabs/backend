using ClassLibrary1.Homes.Extensions;
using ClassLibrary1.Homes.Features.GetHomes;
using ClassLibrary1.Homes.Features.PostHome;
using Microsoft.AspNetCore.Http.HttpResults;
using Senswave.Homes.Api.Homes.Features.DeleteHome;
using Senswave.Homes.Api.Homes.Features.GetHome;
using Senswave.Homes.Api.Homes.Features.PatchHome;
using Senswave.Homes.Application.Homes.Features.DeleteHome;
using Senswave.Homes.Application.Homes.Features.GetHome;
using Senswave.Homes.Application.Homes.Features.GetHomes;
using Senswave.Shared.Resulting;

namespace ClassLibrary1.Homes.Controllers;

[ApiController]
[Route("api/homes")]
[Authorize(AuthenticationSchemes = "Identity.Bearer")]
public class HomeController(IMediator mediator, IRequestContext context)
{
    
    [HttpGet("homes")]
    [ProducesResponseType(typeof(IEnumerable<HomeListItemDto>), 200)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    public async Task<IResult> GetUserHomes([FromQuery] int page = 1, [FromQuery] int size = 5)
    {
        var query = new GetHomesQuery
        {
            Page = page,
            Size = size,
            UserId = context.UserId
        };
        
        var result = await mediator.Send(query);

        if (result.IsFailure)
            return result.ToResultsDetails();

        var data = result.Data
            .Select(x => x.ToListItemDto());

        return Results.Ok(data);
    }
    
    [HttpGet("home/{homeId}")]
    [ProducesResponseType(typeof(HomeDto), 200)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    public async Task<IResult> GetHome([FromRoute] Guid homeId)
    {
        var query = new GetHomeQuery
        {
            UserId = context.UserId,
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
    
    [HttpPost("home")]
    [ProducesResponseType(typeof(IEnumerable<HomeListItemDto>), 200)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    [ProducesResponseType(typeof(ProblemDetails), 409)]
    public async Task<IResult> PostHome([FromBody] PostHomeDto request)
    {
        var command = request.ToCommand(context.UserId);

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

    [HttpDelete("home/{homeId}")]
    [ProducesResponseType(typeof(HomeDeletedDto), 200)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    public async Task<IResult> DeleteHome([FromRoute] Guid homeId)
    {
        var command = new DeleteHomeCommand
        {
            UserId = context.UserId,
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

    [HttpPatch("home/{homeId}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    public async Task<IResult> PatchHomeDetails([FromRoute] Guid homeId, [FromBody] PatchHomeDto patchHomeDto)
    {
        var command = patchHomeDto.ToCommand(context.UserId, homeId);

        var result = await mediator.Send(command);

        if (result.IsFailure)
        {
            return result.ToResultsDetails();
        }

        var response = result.Data.ToPatchResponse();

        return Results.Ok(response);
    }
    
}