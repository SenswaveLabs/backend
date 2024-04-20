using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Senswave.Abstractions.Contexts;
using Senswave.Homes.Application.Extensions;
using Senswave.Homes.Application.Features.GetHomes;
using Senswave.Homes.Application.Homes.Features.GetHomes;
using Senswave.Shared.Extensions;

namespace Senswave.Homes.Application.Controllers;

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
    
}