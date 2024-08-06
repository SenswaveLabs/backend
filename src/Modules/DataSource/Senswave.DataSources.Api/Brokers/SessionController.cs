using Senswave.DataSources.Api.Brokers.Extensions;
using Senswave.DataSources.Api.Brokers.Features.GetBrokers;
using Senswave.DataSources.Api.Brokers.Features.GetSessions;
using Senswave.DataSources.Application.Brokers.Features.GetSessions;

namespace Senswave.DataSources.Api.Brokers;

[ApiController]
[Route("api/datasources/brokers/{brokerId}")]
[Authorize(AuthenticationSchemes = "Identity.Bearer")]
public class SessionController(IMediator mediator, IRequestContext context)
{
    [HttpGet("sessions")]
    [ProducesResponseType(typeof(BrokerListDto), 200)]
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
}
