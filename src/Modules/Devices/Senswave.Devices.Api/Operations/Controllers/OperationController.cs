using Senswave.Abstractions.Contexts;
using Senswave.Devices.Api.Operations.Contracts.GetOperations;
using Senswave.Devices.Api.Operations.Extensions;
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
    
}