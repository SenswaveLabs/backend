using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Senswave.Abstractions.Contexts;
using Senswave.DataSources.Application.Contracts;
using Senswave.DataSources.Application.Extensions;
using Senswave.DataSources.Domain.BrokerConnections.Commands;
using Senswave.DataSources.Domain.BrokerConnections.Queries;
using Senswave.Shared.Extensions;

namespace Senswave.DataSources.Application.Controllers;

[ApiController]
[Route("api/datasources/brokers")]
[Authorize(AuthenticationSchemes = "Identity.Bearer")]
public class BrokerConnectionsController(IMediator mediator, IRequestContext context)
{
    [HttpGet("connections")]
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

    [HttpPost("connections")]
    [ProducesResponseType(typeof(BrokerConnectionCreatedDto), 200)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    [ProducesResponseType(typeof(ProblemDetails), 409)]
    public async Task<IResult> PostDataSources([FromBody] PostBrokerConnectionDto request)
    {
        var command = request.ToCommand(context.UserId);

        var result = await mediator.Send(command);

        if (result.IsFailure)
            return result.ToResultsDetails();

        var response = new BrokerConnectionCreatedDto
        {
            Id = result.Data.Id
        };

        return Results.Created($"/{result.Data.Id}", response);
    }

    [HttpDelete("connections/{brokerId}")]
    [ProducesResponseType(typeof(BrokerConnectionDeletedDto), 200)]
    [ProducesResponseType(typeof(ProblemDetails), 404)] // Not Found in the database
    public async Task<IResult> DeleteDataSource([FromRoute] Guid brokerId)
    {
        // Insert brokerId to command
        var command = new DeleteBrokerConnectionCommand
        {
            Id = brokerId,
            UserId = context.UserId
        };
        
        var result = await mediator.Send(command);

        if (result.IsFailure)
        {
            return result.ToResultsDetails();
        }
        
        var response = new BrokerConnectionDeletedDto{Id = brokerId};

        return Results.Ok(response);
    }
}
