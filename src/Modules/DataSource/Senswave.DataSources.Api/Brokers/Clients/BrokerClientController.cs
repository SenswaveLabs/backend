using Senswave.DataSources.Api.Brokers.Clients.Features.GetClientState;
using Senswave.DataSources.Api.Brokers.Clients.Features.RestartClient;
using Senswave.DataSources.Api.Brokers.Clients.Features.StartClient;
using Senswave.DataSources.Api.Brokers.Clients.Features.StopClient;
using Senswave.DataSources.Application.Brokers.Clients.ClientState;

namespace Senswave.DataSources.Api.Brokers.Clients;

[ApiController]
[Route("api/datasources")]
[Authorize(AuthenticationSchemes = "Identity.Bearer")]
public class BrokerClientController(IMediator mediator, IRequestContext context)
{
    [HttpPost("brokers/{brokerId:guid}/clients")]
    [ProducesResponseType(204)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    public async Task<IResult> StartClient(Guid brokerId, StartClientDto request)
    {
        var command = request.ToCommand(brokerId, context.UserId);

        var result = await mediator.Send(command);

        if (result.IsFailure)
            return result.ToResultsDetails();

        return Results.NoContent();
    }

    [HttpDelete("brokers/{brokerId:guid}/clients")]
    [ProducesResponseType(204)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    public async Task<IResult> StopConnection(Guid brokerId)
    {
        var command = brokerId.ToStopClientCommand(context.UserId);

        var result = await mediator.Send(command);

        if (result.IsFailure)
            return result.ToResultsDetails();

        return Results.NoContent();
    }

    [HttpGet("brokers/{brokerId:guid}/clients")]
    [ProducesResponseType(typeof(GetClientStateResponse), 200)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    public async Task<IResult> GetStatus(Guid brokerId)
    {
        var query = new ClientStateQuery
        {
            BrokerId = brokerId,
            UserId = context.UserId
        };

        var result = await mediator.Send(query);

        if (result.IsFailure)
            return result.ToResultsDetails();

        var response = result.ToClientStateResponse();

        return Results.Ok(response);
    }

    [HttpPatch("brokers/{brokerId:guid}/clients/restart")]
    [ProducesResponseType(204)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    public async Task<IResult> RestartClient(Guid brokerId)
    {
        var command = brokerId.ToRestartClientCommand(context.UserId);

        var result = await mediator.Send(command);

        if (result.IsFailure)
            return result.ToResultsDetails();

        return Results.NoContent();
    }
}
