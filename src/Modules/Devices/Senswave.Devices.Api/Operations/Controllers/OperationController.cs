using Senswave.Abstractions.Contexts;
using Senswave.Devices.Api.Operations.Contracts.GetOperation;
using Senswave.Devices.Api.Operations.Contracts.GetOperations;
using Senswave.Devices.Api.Operations.Contracts.PostOperation;
using Senswave.Devices.Api.Operations.Contracts.PatchOperation;
using Senswave.Devices.Api.Operations.Extensions;
using Senswave.Devices.Application.Operations.Features.DeleteOperation;
using Senswave.Devices.Application.Operations.Features.GetOperation;
using Senswave.Devices.Application.Operations.Features.GetOperations;
using Senswave.Shared.Extensions;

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
        {
            return result.ToResultsDetails();
        }

        var response = result.Data.ToDetailDto();

        return Results.Ok(response);
    }

    [HttpPost]
    [ProducesResponseType(typeof(OperationCreatedDto), 201)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    public async Task<IResult> PostOperation([FromBody] PostOperationDto postOperationDto)
    {
        var command = postOperationDto.ToCommand(context.SessionUserId);
        
        var result = await mediator.Send(command);

        if (result.IsFailure)
            return result.ToResultsDetails();
        
        var response = new OperationCreatedDto
        {
            Id = result.Data
        };

        return Results.Created($"/{result.Data}", response);
    }

    [HttpPatch("{operationId:guid}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    public async Task<IResult> PatchOperation([FromRoute] Guid operationId, [FromBody] PatchOperationDto request)
    {
        var command = request.ToCommand(operationId, context.SessionUserId);

        var result = await mediator.Send(command);

        if (result.IsFailure)
            return result.ToResultsDetails();

        return Results.NoContent();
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