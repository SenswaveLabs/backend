using Senswave.Homes.Api.Rooms.Features.CreateRoom;
using Senswave.Homes.Api.Rooms.Features.DisplayRooms;
using Senswave.Homes.Api.Rooms.Features.UpdateRoom;
using Senswave.Homes.Application.Rooms.Features.DisplayRooms;

namespace Senswave.Homes.Api.Rooms;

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
    public async Task<IResult> CreateRoom([FromBody] CreateRoomRequest request, [FromRoute] Guid homeId)
    {
        var command = request.ToCommand(context.UserId, homeId);

        var result = await mediator.Send(command);

        if (result.IsFailure)
            return result.ToResultsDetails();

        var response = result.ToCreatedResponse();

        return Results.Created($"/{result.Data.Id}", response);
    }

    [HttpPatch("homes/{homeId:guid}/rooms/{roomId:guid}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 409)]
    public async Task<IResult> UpdateRoom([FromBody] UpdateRoomRequest request, [FromRoute] Guid roomId)
    {
        var command = request.ToCommand(context.UserId, roomId);

        var result = await mediator.Send(command);

        if (result.IsFailure)
            return result.ToResultsDetails();

        return Results.NoContent();
    }

    [HttpGet("homes/{homeId:guid}/rooms/display")]
    [ProducesResponseType(typeof(DisplayRoomsResponse), 200)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 409)]
    public async Task<IResult> GetRooms(Guid homeId)
    {
        var query = new DisplayRoomsQuery
        {
            UserId = context.UserId,
            HomeId = homeId
        };

        var result = await mediator.Send(query);

        if (result.IsFailure)
            return result.ToResultsDetails();

        var response = result.ToResponse();

        return Results.Ok(response);
    }
}
