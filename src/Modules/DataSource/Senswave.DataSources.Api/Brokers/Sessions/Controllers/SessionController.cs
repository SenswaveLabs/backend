using Senswave.DataSources.Api.Brokers.Brokers.Features.GetBrokers;
using Senswave.DataSources.Api.Brokers.Sessions.Extensions;
using Senswave.DataSources.Api.Brokers.Sessions.Features.GetSession;
using Senswave.DataSources.Api.Brokers.Sessions.Features.GetSessions;
using Senswave.DataSources.Application.Brokers.Sessions.GetSession;
using Senswave.DataSources.Application.Brokers.Sessions.GetSessions;

namespace Senswave.DataSources.Api.Brokers.Sessions.Controllers;

[ApiController]
[Route("api/datasources/brokers/{brokerId}")]
[Authorize(AuthenticationSchemes = "Identity.Bearer")]
public class SessionController(IMediator mediator, IRequestContext context)
{
    [HttpGet("sessions")]
    [ProducesResponseType(typeof(SessionsDto), 200)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    public async Task<IResult> GetSessions([FromRoute] Guid brokerId, [FromQuery] int page = 1, [FromQuery] int size = 5)
    {
        var query = new GetSessionsQuery
        {
            UserId = context.SessionUserId,
            BrokerId = brokerId,
            Page = page,
            Size = size
        };

        var result = await mediator.Send(query);

        if (result.IsFailure)
            return result.ToResultsDetails();

        var response = new SessionsDto
        {
            Items = result.Data
            .Select(x => x.ToListItemDto())
        };

        return Results.Ok(response);
    }

    [HttpGet("sessions/{sessionId}")]
    [ProducesResponseType(typeof(SessionDto), 200)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    public async Task<IResult> GetSession([FromRoute] Guid brokerId, [FromRoute] Guid sessionId)
    {
        var query = new GetSessionQuery
        {
            UserId = context.SessionUserId,
            BrokerId = brokerId,
            SessionId = sessionId
        };

        var result = await mediator.Send(query);

        if (result.IsFailure)
            return result.ToResultsDetails();

        return Results.Ok(result.Data.ToDto());
    }
}
