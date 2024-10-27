using Senswave.Abstractions.Contexts;
using Senswave.Devices.Api.Operations.Extensions;
using Senswave.Devices.Api.Operations.Features.PutOperationValue;
using Senswave.Shared.Extensions;

namespace Senswave.Devices.Api.Operations.Controllers;

[ApiController]
[Route("api/operations")]
[Authorize(AuthenticationSchemes = "Identity.Bearer")]
public class OperationValueController(IMediator mediator, IRequestContext context)
{
    [HttpPut("{operationId:guid}/action")]
    [ProducesResponseType(204)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    public async Task<IResult> OperationAction([FromBody] PutOperationValueDto dto, [FromRoute] Guid operationId)
    {
        var command = dto.ToCommand(context.SessionUserId, operationId);

        var result = await mediator.Send(command);

        if (result.IsFailure)
        {
            return result.ToResultsDetails();
        }

        return Results.NoContent();
    }
}
