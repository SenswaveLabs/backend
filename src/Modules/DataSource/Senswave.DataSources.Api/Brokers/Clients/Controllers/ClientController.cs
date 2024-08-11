using Senswave.DataSources.Api.Brokers.Clients.Extensions;
using Senswave.DataSources.Api.Brokers.Clients.Features.GetClientState;
using Senswave.DataSources.Api.Brokers.Clients.Features.StartClient;
using Senswave.DataSources.Application.Brokers.Clients.GetClientState;
using Senswave.DataSources.Application.Brokers.Clients.RestartClient;
using Senswave.DataSources.Application.Brokers.Clients.StopClient;

namespace Senswave.DataSources.Api.Brokers.Clients.Controllers;

[ApiController]
[Route("api/datasources/clients")]
[Authorize(AuthenticationSchemes = "Identity.Bearer")]
public class ClientController(IMediator mediator, IRequestContext context)
{
    [HttpPost("{brokerId:guid}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    public async Task<IResult> StartConnection(Guid brokerId, StartClientDto request)
    {
        var command = request.ToCommand(brokerId, context.SessionUserId);

        var result = await mediator.Send(command);

        if (result.IsFailure)
            return result.ToResultsDetails();

        return Results.NoContent();
    }

    [HttpDelete("{brokerId:guid}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    public async Task<IResult> StopConnection(Guid brokerId)
    {
        var command = new StopClientCommand
        {
            BrokerId = brokerId,
            UserId = context.SessionUserId
        };

        var result = await mediator.Send(command);

        if (result.IsFailure)
            return result.ToResultsDetails();

        return Results.NoContent();
    }

    [HttpGet("{brokerId:guid}")]
    [ProducesResponseType(typeof(GetClientStateResponse), 200)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    public async Task<IResult> GetStatus(Guid brokerId)
    {
        var query = new ClientStateQuery
        {
            BrokerId = brokerId,
            UserId = context.SessionUserId
        };

        var result = await mediator.Send(query);

        if (result.IsFailure)
            return result.ToResultsDetails();

        var response = new GetClientStateResponse
        {
            ConnectionStatus = result.Data.State.ToString(),
            LatestSessionId = result.Data.LatestSession,
        };

        return Results.Ok(response);
    }

    [HttpPatch("{brokerId:guid}/restart")]
    [ProducesResponseType(typeof(GetClientStateResponse), 204)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    public async Task<IResult> RestartClient(Guid brokerId)
    {
        var query = new RestartClientCommand
        {
            BrokerId = brokerId,
            UserId = context.SessionUserId
        };

        var result = await mediator.Send(query);

        if (result.IsFailure)
            return result.ToResultsDetails();

        return Results.NoContent();
    }
}
