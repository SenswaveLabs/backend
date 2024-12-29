using Senswave.Abstractions.Contexts;
using Senswave.Devices.Api.Operations.Extensions;
using Senswave.Devices.Application.Operations.Features.DeleteOperation;
using Senswave.Devices.Application.Operations.Features.GetOperation;
using Senswave.Devices.Application.Operations.Features.GetOperations;
using Senswave.Shared.Extensions;
using Senswave.Devices.Api.Operations.Features.GetOperation;
using Senswave.Devices.Api.Operations.Features.GetOperations;
using Senswave.Devices.Api.Operations.Features.PostOperation;

namespace Senswave.Devices.Api.Operations.Controllers;

[ApiController]
[Route("api/operations")]
[Authorize(AuthenticationSchemes = "Identity.Bearer")]
public class OperationController(IMediator mediator, IRequestContext context)
{
    [HttpGet]
    [ProducesResponseType(typeof(OperationListDto), 200)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    public async Task<IResult> GetOperationsByDevice([FromQuery] Guid deviceId,
        [FromQuery] int page = 1,
        [FromQuery] int size = 10)
    {
        var query = new GetOperationsQuery
        {
            UserId = context.SessionUserId,
            DeviceId = deviceId,
            Page = page,
            Size = size
        };

        var result = await mediator.Send(query);

        if (result.IsFailure)
            return result.ToResultsDetails();

        var response = new OperationListDto
        {
            Items = result.Data
            .Select(o => o.ToListItemDto())
        };

        return Results.Ok(response);
    }

    [HttpGet("{operationId:guid}")]
    [ProducesResponseType(typeof(OperationDetailsDto), 200)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    public async Task<IResult> GetOperation([FromRoute] Guid operationId)
    {
        var query = new GetOperationQuery
        {
            OperationId = operationId,
            UserId = context.SessionUserId
        };

        var result = await mediator.Send(query);

        if (result.IsFailure)
            return result.ToResultsDetails();
        
        var response = result.Data.ToDetailDto();

        return Results.Ok(response);
    }

    [HttpPost]
    [ProducesResponseType(typeof(OperationCreatedResponse), 201)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    public async Task<IResult> PostOperation([FromBody] CreateOperationRequest postOperationDto)
    {
        var command = postOperationDto.ToCommand(context.SessionUserId);

        var result = await mediator.Send(command);

        if (result.IsFailure)
            return result.ToResultsDetails();

        var response = new OperationCreatedResponse
        {
            Id = result.Data
        };

        return Results.Created($"/{result.Data}", response);
    }

    [HttpDelete("{operationId:guid}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    public async Task<IResult> DeleteOperation([FromRoute] Guid operationId)
    {
        var command = new DeleteOperationCommand
        {
            OwnerId = context.SessionUserId,
            OperationId = operationId
        };

        var result = await mediator.Send(command);

        if (result.IsFailure)
            return result.ToResultsDetails();

        return Results.NoContent();
    }
}