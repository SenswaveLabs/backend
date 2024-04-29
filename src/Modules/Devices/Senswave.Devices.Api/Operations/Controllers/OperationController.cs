using Senswave.Abstractions.Contexts;
using Senswave.Devices.Api.Operations.Contracts.GetOperation;
using Senswave.Devices.Api.Operations.Contracts.GetOperations;
using Senswave.Devices.Api.Operations.Extensions;
using Senswave.Devices.Application.Operations.Features.GetOperation;
using Senswave.Devices.Application.Operations.Features.GetOperations;
using Senswave.Shared.Extensions;

namespace Senswave.Devices.Api.Operations.Controllers;

[ApiController]
[Route("api/operations")]
[Authorize(AuthenticationSchemes = "Identity.Bearer")]
public class OperationController(IMediator mediator, IRequestContext context)
{

    [HttpGet("home/{homeId}")]
    [ProducesResponseType(typeof(IEnumerable<OperationDto>), 200)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    public async Task<IResult> GetOperationsToHome([FromRoute] Guid homeId, 
        [FromQuery] int page=1,
        [FromQuery] int size=10)
    {
        var query = new GetOperationsQuery
        {
            UserId = context.SessionUserId,
            HomeId = homeId,
            Page = page,
            Size = size
        };
    
        var result = await mediator.Send(query);
    
        if (result.IsFailure)
            return result.ToResultsDetails();

        var response = result.Data
            .Select(o => o.ToListItemDto(homeId));
        
        return Results.Ok(response);
    }


    [HttpGet("{operationId}")]
    [ProducesResponseType(typeof(OperationDetailsDto), 200)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    public async Task<IResult> GetOperationsToHome([FromRoute] Guid operationId)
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
    
}