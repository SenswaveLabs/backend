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

namespace Senswave.DataSources.Api.Brokers.Controllers;

[ApiController]
[Route("api/datasources/brokers")]
[Authorize(AuthenticationSchemes = "Identity.Bearer")]
public class BrokerController(IMediator mediator, IRequestContext context)
{
    [HttpGet("connections")]
    [ProducesResponseType(typeof(IEnumerable<BrokerListItemDto>), 200)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    public async Task<IResult> GetUserBrokers([FromQuery] int page = 1, [FromQuery] int size = 5)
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

        var data = result.Data
            .Select(x => x.ToListItemDto());

        return Results.Ok(data);
    }

    [HttpGet("connections/{brokerId}")]
    [ProducesResponseType(typeof(BrokerDto), 200)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    public async Task<IResult> GetUserBroker([FromRoute] string brokerId)
    {
        var query = new GetBrokerQuery
        {
            OwnerId = context.UserId,
            BrokerId = brokerId
        };

        var result = await mediator.Send(query);

        if (result.IsFailure)
            return result.ToResultsDetails();

        var data = result.Data.ToListItemDto();

        return Results.Ok(data);
    }

    [HttpPut("connections/{brokerId}/credentials")]
    [ProducesResponseType(typeof(PutBrokerCredentialsDto), 204)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    public async Task<IResult> PutBrokerCredentials([FromRoute] string brokerId, PutBrokerCredentialsDto dto)
    {
        var query = new PutBrokerCredentialsCommand
        {
            OwnerId = context.UserId,
            Password = dto.Password,
            Username = dto.Username,
            BrokerId = brokerId
        };

        var result = await mediator.Send(query);

        if (result.IsFailure)
            return result.ToResultsDetails();

        return Results.NoContent();
    }

    [HttpPatch("connections/{brokerId}")]
    [ProducesResponseType(typeof(PutBrokerCredentialsDto), 204)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    public async Task<IResult> PatchBrokerCredentials([FromRoute] string brokerId, PatchBrokerDto dto)
    {
        var query = new PatchBrokerCommand
        {
            OwnerId = context.UserId,
            BrokerId = brokerId,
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

    [HttpPost("connections")]
    [ProducesResponseType(typeof(BrokerCreatedDto), 201)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    [ProducesResponseType(typeof(ProblemDetails), 409)]
    public async Task<IResult> PostBroker([FromBody] PostBrokerDto request)
    {
        var command = request.ToCommand(context.UserId);

        var result = await mediator.Send(command);

        if (result.IsFailure)
            return result.ToResultsDetails();

        var response = new BrokerCreatedDto
        {
            Id = result.Data.Id
        };

        return Results.Created($"/{result.Data.Id}", response);
    }

    [HttpDelete("connections/{brokerId}")]
    [ProducesResponseType(typeof(BrokerDeletedDto), 200)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    public async Task<IResult> DeleteBroker([FromRoute] Guid brokerId)
    {
        var command = new DeleteBrokerCommand
        {
            Id = brokerId,
            UserId = context.UserId
        };

        var result = await mediator.Send(command);

        if (result.IsFailure)
        {
            return result.ToResultsDetails();
        }

        var response = new BrokerDeletedDto { Id = brokerId };

        return Results.Ok(response);
    }
}
