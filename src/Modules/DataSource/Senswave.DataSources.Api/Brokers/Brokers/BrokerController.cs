using Senswave.DataSources.Api.Brokers.Brokers.Features.CreatedBroker;
using Senswave.DataSources.Api.Brokers.Brokers.Features.DeleteBroker;
using Senswave.DataSources.Api.Brokers.Brokers.Features.GetBroker;
using Senswave.DataSources.Api.Brokers.Brokers.Features.GetBrokers;
using Senswave.DataSources.Api.Brokers.Brokers.Features.UpdateBroker;
using Senswave.DataSources.Application.Brokers.Brokers.Features.GetBroker;
using Senswave.DataSources.Application.Brokers.Brokers.Features.GetBrokers;

namespace Senswave.DataSources.Api.Brokers.Brokers;

[ApiController]
[Route("api/datasources/brokers")]
[Authorize(AuthenticationSchemes = "Identity.Bearer")]
public class BrokerController(IMediator mediator, IRequestContext context)
{
    [HttpGet]
    [ProducesResponseType(typeof(GetBrokersResponse), 200)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    public async Task<IResult> GetBrokers([FromQuery] int page = 1, [FromQuery] int size = 5)
    {
        var query = new GetBrokersQuery
        {
            UserId = context.UserId,
            Page = page,
            Size = size
        };

        var result = await mediator.Send(query);

        if (result.IsFailure)
            return result.ToResultsDetails();

        var response = result.ToBrokersResponse();

        return Results.Ok(response);
    }

    [HttpGet("{brokerId:guid}")]
    [ProducesResponseType(typeof(BrokerDto), 200)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    public async Task<IResult> GetBroker([FromRoute] Guid brokerId)
    {
        var query = new GetBrokerQuery
        {
            UserId = context.UserId,
            BrokerId = brokerId
        };

        var result = await mediator.Send(query);

        if (result.IsFailure)
            return result.ToResultsDetails();

        var response = result.ToBrokerResponse();

        return Results.Ok(response);
    }

    [HttpPatch("{brokerId:guid}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 409)]
    public async Task<IResult> UpdateBroker([FromRoute] Guid brokerId, UpdateBrokerRequest request)
    {
        var command = request.ToCommand(context.UserId, brokerId);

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
    public async Task<IResult> CreateBroker([FromBody] CreateBrokerRequest request)
    {
        var command = request.ToCommand(context.UserId);

        var result = await mediator.Send(command);

        if (result.IsFailure)
            return result.ToResultsDetails();

        var response = result.ToBrokerCreatedResponse();

        return Results.Created($"/{result.Data.Id}", response);
    }

    [HttpDelete("{brokerId:guid}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    public async Task<IResult> DeleteBroker([FromRoute] Guid brokerId)
    {
        var command = brokerId.ToDeleteBrokerCommand(context.UserId);

        var result = await mediator.Send(command);

        if (result.IsFailure)
            return result.ToResultsDetails();

        return Results.NoContent();
    }
}
