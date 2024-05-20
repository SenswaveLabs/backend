using Senswave.DataSources.Api.Brokers.Extensions;
using Senswave.DataSources.Api.Brokers.Features.DeleteBroker;
using Senswave.DataSources.Api.Brokers.Features.GetBroker;
using Senswave.DataSources.Api.Brokers.Features.GetBrokers;
using Senswave.DataSources.Api.Brokers.Features.PatchBroker;
using Senswave.DataSources.Api.Brokers.Features.PostBroker;
using Senswave.DataSources.Api.Brokers.Features.PutCredentials;
using Senswave.DataSources.Application.Brokers.Features.DeleteBroker;
using Senswave.DataSources.Application.Brokers.Features.GetBroker;
using Senswave.DataSources.Application.Brokers.Features.GetBrokers;
using Senswave.DataSources.Application.Brokers.Features.PatchBroker;
using Senswave.DataSources.Application.Brokers.Features.PutBrokerCredentials;
using Senswave.Infrastructure.Extensions;

namespace Senswave.DataSources.Api.Brokers.Controllers;

[ApiController]
[Route("api/datasources/brokers")]
[Authorize(AuthenticationSchemes = "Identity.Bearer")]
public class BrokerController(IMediator mediator, IRequestContext context)
{
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<BrokerListItemDto>), 200)]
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

        var data = result.Data
            .Select(x => x.ToListItemDto());

        return Results.Ok(data);
    }

    [HttpGet("{brokerId}")]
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

        var data = result.Data.ToDto();

        return Results.Ok(data);
    }

    [HttpPut("{brokerId}/credentials")]
    [ProducesResponseType(204)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    public async Task<IResult> PutBrokerCredentials([FromRoute] string brokerId, PutBrokerCredentialsDto dto)
    {
        var query = new PutBrokerCredentialsCommand
        {
            UserId = context.SessionUserId,
            Password = dto.Password,
            Username = dto.Username,
            BrokerId = brokerId.ToGuid()
        };

        var result = await mediator.Send(query);

        if (result.IsFailure)
            return result.ToResultsDetails();

        return Results.NoContent();
    }

    [HttpPatch("{brokerId}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 409)]
    public async Task<IResult> PatchBrokerCredentials([FromRoute] string brokerId, PatchBrokerDto dto)
    {
        var query = new PatchBrokerCommand
        {
            UserId = context.SessionUserId,
            BrokerId = brokerId.ToGuid(),
            Name = dto.Name,
            Description = dto.Description,
            Url = dto.Url,
            ClientName = dto.ClientName,
            Port = dto.Port,
            Protocol = dto.Protocol
        };

        var result = await mediator.Send(query);

        if (result.IsFailure)
            return result.ToResultsDetails();

        return Results.NoContent();
    }

    [HttpPost]
    [ProducesResponseType(typeof(BrokerCreatedDto), 201)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    [ProducesResponseType(typeof(ProblemDetails), 409)]
    public async Task<IResult> PostBroker([FromBody] PostBrokerDto request)
    {
        var command = request.ToCommand(context.SessionUserId);

        var result = await mediator.Send(command);

        if (result.IsFailure)
            return result.ToResultsDetails();

        var response = new BrokerCreatedDto
        {
            Id = result.Data.Id
        };

        return Results.Created($"/{result.Data.Id}", response);
    }

    [HttpDelete("{brokerId}")]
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
