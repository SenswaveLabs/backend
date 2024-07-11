using Senswave.Homes.Api.Homes.Extensions;
using Senswave.Homes.Api.Homes.Features.PatchRoom;
using Senswave.Homes.Api.Homes.Features.PostRoom;

namespace Senswave.Homes.Api.Homes.Controllers;

[ApiController]
[Route("api/homes")]
[Authorize(AuthenticationSchemes = "Identity.Bearer")]
public class RoomController(IMediator mediator, IRequestContext context)
{
    [HttpPost("homes/{homeId:guid}/rooms")]
    [ProducesResponseType(201)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 409)]
    public async Task<IResult> PostRoom([FromBody] PostRoomDto request, [FromRoute] Guid homeId)
    {
        var command = request.ToCommand(context.SessionUserId, homeId);

        var result = await mediator.Send(command);

        if (result.IsFailure)
        {
            return result.ToResultsDetails();
        }

        var response = new RoomCreatedDto
        {
            Id = result.Data.Id
        };

        return Results.Created($"/{result.Data.Id}", response);
    }

    [HttpPatch("homes/{homeId:guid}/rooms/{roomId:guid}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 409)]
    public async Task<IResult> PatchRoom([FromBody] PatchRoomDto request, [FromRoute] Guid roomId)
    {
        var command = request.ToCommand(context.SessionUserId, roomId);

        var result = await mediator.Send(command);

        if (result.IsFailure)
        {
            return result.ToResultsDetails();
        }

        return Results.NoContent();
    }
}
