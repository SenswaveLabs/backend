using Senswave.Abstractions.Contexts;
using Senswave.Devices.Api.Devices.Extensions;
using Senswave.Devices.Api.Devices.Features.DisplayDtos;
using Senswave.Devices.Api.Devices.Features.GetDevice;
using Senswave.Devices.Api.Devices.Features.GetDevices;
using Senswave.Devices.Api.Devices.Features.PatchDevice;
using Senswave.Devices.Api.Devices.Features.PostDevice;
using Senswave.Devices.Api.Devices.Features.TileAction;
using Senswave.Devices.Api.ShareDevices.Extensions;
using Senswave.Devices.Application.Devices.Features.DeleteDevice;
using Senswave.Devices.Application.Devices.Features.DisplayDevice;
using Senswave.Devices.Application.Devices.Features.DisplayDevices;
using Senswave.Devices.Application.Devices.Features.GetDevice;
using Senswave.Devices.Application.Devices.Features.GetDevices;
using Senswave.Shared.Extensions;

namespace Senswave.Devices.Api.Devices;

[ApiController]
[Route("api/devices")]
[Authorize(AuthenticationSchemes = "Identity.Bearer")]
public class DeviceController(IMediator mediator, IRequestContext context)
{
    [HttpPost("{deviceId:guid}/tile/action")]
    [ProducesResponseType(typeof(DisplayDeviceDto), 200)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    public async Task<IResult> OperationAction([FromBody] DeviceTileActionDto dto, [FromRoute] Guid deviceId)
    {
        var command = dto.ToCommand(context.SessionUserId, deviceId);

        var result = await mediator.Send(command);

        if (result.IsFailure)
            return result.ToResultsDetails();

        var response = result.Data.ToDto();

        return Results.Ok(response);
    }

    [HttpGet("display")]
    [ProducesResponseType(typeof(DisplayDeviceListDto), 200)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    public async Task<IResult> DisplayDevices([FromQuery] Guid homeId, [FromQuery] int? page, [FromQuery] int? size)
    {
        var query = new DisplayDevicesQuery
        {
            UserId = context.SessionUserId,
            HomeReferenceId = homeId
        };

        if (page.HasValue) 
            query.Page = page.Value;

        if (size.HasValue) 
            query.Size = size.Value;

        var result = await mediator.Send(query);

        if (result.IsFailure)
            return result.ToResultsDetails();

        var response = result.Data.ToResponse();

        return Results.Ok(response);
    }

    [HttpGet("{deviceId:guid}/display")]
    [ProducesResponseType(typeof(DisplayDeviceDto), 200)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    public async Task<IResult> DisplayDevice([FromRoute] Guid deviceId)
    {
        var query = new DisplayDeviceQuery
        {
            UserId = context.SessionUserId,
            DeviceId = deviceId
        };

        var result = await mediator.Send(query);

        if (result.IsFailure)
            return result.ToResultsDetails();

        var response = result.Data.ToDto();

        return Results.Ok(response);
    }

    [HttpGet]
    [ProducesResponseType(typeof(DeviceListDto), 200)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    public async Task<IResult> GetDevices([FromQuery] Guid homeId, [FromQuery] int page = 1, [FromQuery] int size = 10)
    {
        var query = new GetDevicesQuery
        {
            UserId = context.SessionUserId,
            HomeId = homeId,
            Page = page,
            Size = size,
        };

        var result = await mediator.Send(query);

        if (result.IsFailure)
            return result.ToResultsDetails();

        var response = new DeviceListDto
        {
            Items = result.Data
            .Select(x => x.ToDto())
        };

        return Results.Ok(response);
    }

    [HttpGet("{deviceId:guid}")]
    [ProducesResponseType(typeof(IEnumerable<DeviceDto>), 200)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    public async Task<IResult> GetDevice([FromRoute] Guid deviceId)
    {
        var query = new GetDeviceQuery
        {
            DeviceId = deviceId,
            UserId = context.SessionUserId
        };

        var result = await mediator.Send(query);

        if (result.IsFailure)
            return result.ToResultsDetails();

        var data = result.Data.ToDto();

        return Results.Ok(data);
    }

    [HttpPost]
    [ProducesResponseType(typeof(DeviceCreated), 201)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    public async Task<IResult> PostDevice([FromBody] PostDeviceDto deviceDto)
    {
        var command = deviceDto.ToCommand(context.SessionUserId);

        var result = await mediator.Send(command);

        if (result.IsFailure)
            return result.ToResultsDetails();

        var response = new DeviceCreated
        {
            Id = result.Data.Id
        };

        return Results.Created($"/{result.Data.Id}", response);
    }

    [HttpPatch("{deviceId:guid}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 409)]
    public async Task<IResult> PatchDevice([FromRoute] Guid deviceId, [FromBody] PatchDeviceDto request)
    {
        var command = request.ToCommand(context.SessionUserId, deviceId);

        var response = await mediator.Send(command);

        if (response.IsFailure)
        {
            return response.ToResultsDetails();
        }

        return Results.NoContent();
    }

    [HttpDelete("{deviceId:guid}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    public async Task<IResult> DeleteDevice([FromRoute] Guid deviceId)
    {
        var command = new DeleteDeviceCommand
        {
            OwnerId = context.SessionUserId,
            DeviceId = deviceId
        };

        var response = await mediator.Send(command);

        if (response.IsFailure)
            return response.ToResultsDetails();

        return Results.NoContent();
    }
}
