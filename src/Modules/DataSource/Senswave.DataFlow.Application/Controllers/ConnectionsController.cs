using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Senswave.Abstractions.Contexts;
using Senswave.DataSource.Application.Contracts;
using Senswave.DataSource.Application.Extensions;
using Senswave.DataSource.Domain.Connections.Queries;
using Senswave.Shared.Extensions;

namespace Senswave.DataSource.Application.Controllers;

[Controller]
[Route("api/datasources")]
[Authorize(AuthenticationSchemes = "Identity.Bearer")]
public class ConnectionsController(IMediator mediator, IRequestContext context)
{
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<BrokerConnectionListItemDto>), 200)]
    [ProducesResponseType(401)] 
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 400)] 
    public async Task<IResult> GetDataSources([FromQuery] int page = 1, [FromQuery] int size = 5)
    {
        var query = new GetBrokerConnectionsQuery
        {
            UserId = context.UserId,
            Page = page,
            Size = size
        };

        var result = await mediator.Send(query);
        
        if (result.IsFailure)
            return result.ToResultsDetails();

        var data = result.Data
            .Select(x => x.ToListItemDto());

        return Results.Ok(data);
    }
}
