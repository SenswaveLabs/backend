using Senswave.DataSources.Api.Connection.Extensions;
using Senswave.DataSources.Api.Connection.Features.ConnectionStatus;
using Senswave.DataSources.Api.Connection.Features.StartConnection;
using Senswave.DataSources.Application.Connection.Features.ConnectionStatus;
using Senswave.DataSources.Application.Connection.Features.StopConnection;

namespace Senswave.DataSources.Api.Connection;

[ApiController]
[Route("api/datasources/connections")]
[Authorize(AuthenticationSchemes = "Identity.Bearer")]
public class ConnectionController(IMediator mediator, IRequestContext context)
{
    [HttpPost("{brokerId:guid}")]
    public async Task<IResult> StartConnection(Guid brokerId, StartConnectionDto request)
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
        var command = new StopConnectionCommand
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
        var query = new ConnectionStatusQuery
        {
            BrokerId = brokerId,
            UserId = context.SessionUserId
        };

        var result = await mediator.Send(query);

        if (result.IsFailure)
            return result.ToResultsDetails();

        var response = new ConnectionStatusResponse
        {
            ConnectionStatus = result.Data.ConnectionStatus.ToString()
        };

        return Results.Ok(response);
    }
}
