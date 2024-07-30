using Senswave.DataSources.Api.Brokers.Extensions;
using Senswave.DataSources.Api.Brokers.Features.GetClient;
using Senswave.DataSources.Api.Brokers.Features.StartClient;
using Senswave.DataSources.Application.Brokers.Features.DeleteBroker;
using Senswave.DataSources.Application.Brokers.Features.GetClient;
using Senswave.DataSources.Application.Brokers.Features.StopClient;

namespace Senswave.DataSources.Api.Brokers;

[ApiController]
[Route("api/datasources/clients")]
[Authorize(AuthenticationSchemes = "Identity.Bearer")]
public class ClientController(IMediator mediator, IRequestContext context)
{
    [HttpPost("{brokerId:guid}")]
    public async Task<IResult> StartConnection(Guid brokerId, StartClientDto request)
    {
        var command = request.ToCommand(brokerId, context.SessionUserId);

        var result = await mediator.Send(command);

        if (result.IsFailure)
            return result.ToResultsDetails();

        return Results.NoContent();
    }

    [HttpDelete("{brokerId:guid}")]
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
    public async Task<IResult> GetConnectionStatus(Guid brokerId)
    {
        var query = new GetClientStateQuery
        {
            BrokerId = brokerId,
            UserId = context.SessionUserId
        };

        var result = await mediator.Send(query);

        if (result.IsFailure)
            return result.ToResultsDetails();

        var response = new GetClientStateResponse
        {
            ConnectionStatus = result.Data.ConnectionStatus.ToString()
        };

        return Results.Ok(response);
    }
}
