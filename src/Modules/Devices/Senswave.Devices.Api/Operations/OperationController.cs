using Senswave.Abstractions.Contexts;
using Senswave.Shared.Extensions;
using Senswave.Devices.Api.Operations.Features.DisplayOperations;
using Senswave.Devices.Api.Operations.Features.DisplayOperation;
using Senswave.Devices.Api.Operations.Features.DeleteOperation;
using Senswave.Devices.Api.Operations.Features.CreateOperation;
using Senswave.Devices.Application.Operations.Features.DisplayOperation;
using Senswave.Devices.Application.Operations.Features.DisplayOperations;

namespace Senswave.Devices.Api.Operations;

[ApiController]
[Route("api/devices/operations")]
[Authorize(AuthenticationSchemes = "Identity.Bearer")]
public class OperationController(IMediator mediator, IRequestContext context)
{
    [HttpGet("display")]
    [ProducesResponseType(typeof(DisplayOperationsResponse), 200)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    public async Task<IResult> DisplayOperations([FromQuery] Guid deviceId,
        [FromQuery] int page = 1,
        [FromQuery] int size = 10)
    {
        var query = new DisplayOperationsQuery
        {
            UserId = context.UserId,
            DeviceId = deviceId,
            Page = page,
            Size = size
        };

        var result = await mediator.Send(query);

        if (result.IsFailure)
            return result.ToResultsDetails();

        var response = result.ToDisplayOperationResponse();

        return Results.Ok(response);
    }

    [HttpGet("{operationId:guid}")]
    [ProducesResponseType(typeof(GetOperationResponse), 200)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    public async Task<IResult> GetOperation([FromRoute] Guid operationId)
    {
        var query = new GetOperationQuery
        {
            OperationId = operationId,
            UserId = context.UserId
        };

        var result = await mediator.Send(query);

        if (result.IsFailure)
            return result.ToResultsDetails();

        var response = result.ToOperationResponse();

        return Results.Ok(response);
    }

    [HttpPost]
    [ProducesResponseType(typeof(OperationCreatedResponse), 201)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    public async Task<IResult> PostOperation([FromBody] CreateOperationRequest request)
    {
        var command = request.ToCommand(context.UserId);

        var result = await mediator.Send(command);

        if (result.IsFailure)
            return result.ToResultsDetails();

        var response = result.ToOperationCreatedResponse();

        return Results.Created($"/{result.Data.Id}", response);
    }

    [HttpDelete("{operationId:guid}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    public async Task<IResult> DeleteOperation([FromRoute] Guid operationId)
    {
        var command = operationId.ToDeleteOperationCommand(context.UserId);

        var result = await mediator.Send(command);

        if (result.IsFailure)
            return result.ToResultsDetails();

        return Results.NoContent();
    }
}