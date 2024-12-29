using Senswave.DataSources.Api.Brokers.Brokers.Extensions;
using Senswave.DataSources.Api.Brokers.Brokers.Features.DeleteBroker;
using Senswave.DataSources.Api.Brokers.Brokers.Features.GetBroker;
using Senswave.DataSources.Api.Brokers.Brokers.Features.GetBrokers;
using Senswave.DataSources.Api.Brokers.Brokers.Features.PatchBroker;
using Senswave.DataSources.Api.Brokers.Brokers.Features.PostBroker;
using Senswave.DataSources.Application.Brokers.Brokers.Features.DeleteBroker;
using Senswave.DataSources.Application.Brokers.Brokers.Features.GetBroker;
using Senswave.DataSources.Application.Brokers.Brokers.Features.GetBrokers;
using Senswave.Infrastructure.Extensions;

namespace Senswave.DataSources.Api.Brokers.Brokers.Controllers;

[ApiController]
[Route("api/datasources/brokers")]
[Authorize(AuthenticationSchemes = "Identity.Bearer")]
public class BrokerController(IMediator mediator, IRequestContext context)
{
    [HttpGet]
    [ProducesResponseType(typeof(BrokerListDto), 200)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    public async Task<IResult> GetUserBrokers([FromQuery] int page = 1, [FromQuery] int size = 5)
    {
        var query = new GetBrokersQuery
        {
            UserId = context.SessionUserId,
            Page = page,
            Size = size
        };

        var result = await mediator.Send(query);

        if (result.IsFailure)
            return result.ToResultsDetails();

        var response = new BrokerListDto
        {
            Items = result.Data
            .Select(x => x.ToListItemDto())
        };

        return Results.Ok(response);
    }

    [HttpGet("{brokerId:guid}")]
    [ProducesResponseType(typeof(BrokerDto), 200)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    public async Task<IResult> GetUserBroker([FromRoute] Guid brokerId)
    {
        var query = new GetBrokerQuery
        {
            UserId = context.SessionUserId,
            BrokerId = brokerId
        };

        var result = await mediator.Send(query);

        if (result.IsFailure)
            return result.ToResultsDetails();

        var response = result.Data.ToDto();

        return Results.Ok(response);
    }

    [HttpPatch("{brokerId:guid}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 409)]
    public async Task<IResult> PatchBroker([FromRoute] Guid brokerId, PatchBrokerDto dto)
    {
        var command = dto.ToCommand(context.SessionUserId, brokerId);

        var result = await mediator.Send(command);

        if (result.IsFailure)
            return result.ToResultsDetails();

        return Results.NoContent();
    }

    [HttpPost]
    [ProducesResponseType(typeof(BrokerCreatedResponse), 201)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    [ProducesResponseType(typeof(ProblemDetails), 409)]
    public async Task<IResult> PostBroker([FromBody] CreateBrokerRequest request)
    {
        var command = request.ToCommand(context.SessionUserId);

        var result = await mediator.Send(command);

        if (result.IsFailure)
            return result.ToResultsDetails();

        var response = new BrokerCreatedResponse
        {
            Id = result.Data.Id
        };

        return Results.Created($"/{result.Data.Id}", response);
    }

    [HttpDelete("{brokerId:guid}")]
    [ProducesResponseType(typeof(BrokerDeletedDto), 200)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    public async Task<IResult> DeleteBroker([FromRoute] string brokerId)
    {
        var command = new DeleteBrokerCommand
        {
            BrokerId = brokerId.ToGuid(),
            UserId = context.SessionUserId
        };

        var result = await mediator.Send(command);

        if (result.IsFailure)
        {
            return result.ToResultsDetails();
        }

        var response = new BrokerDeletedDto { Id = brokerId.ToGuid() };

        return Results.Ok(response);
    }
}
