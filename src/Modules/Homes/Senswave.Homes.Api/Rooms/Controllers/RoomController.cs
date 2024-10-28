using Senswave.Homes.Api.Homes.Extensions;
using Senswave.Homes.Api.Rooms.Extensions;
using Senswave.Homes.Api.Rooms.Features.GetRooms;
using Senswave.Homes.Api.Rooms.Features.PatchRoom;
using Senswave.Homes.Api.Rooms.Features.PostRoom;
using Senswave.Homes.Application.Rooms.Features.GetRooms;

namespace Senswave.Homes.Api.Rooms.Controllers;

[ApiController]
[Route("api/homes")]
[Authorize(AuthenticationSchemes = "Identity.Bearer")]
[ApiExplorerSettings(GroupName = "Rooms")]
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

    [HttpGet("homes/{homeId:guid}/rooms")]
    [ProducesResponseType(204)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 409)]
    public async Task<IResult> GetRooms(Guid homeId)
    {
        var query = new GetRoomsQuery
        {
            UserId = context.SessionUserId,
            HomeId = homeId
        };

        var result = await mediator.Send(query);

        if (result.IsFailure)
        {
            return result.ToResultsDetails();
        }

        var dto = new RoomListDto
        {
            Items = result.Data
            .Select(x => new RoomListItemDto { Id = x.Id, Name = x.Name })
            .ToList()
        };

        return Results.Ok(dto);
    }
}
