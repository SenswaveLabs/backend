using Microsoft.AspNetCore.Http.HttpResults;
using Senswave.Abstractions.Contexts;
using Senswave.Devices.Api.Devices.Extensions;
using Senswave.Devices.Api.Devices.Features.GetDevice;
using Senswave.Devices.Api.Devices.Features.GetDevices;
using Senswave.Devices.Api.Devices.Features.PatchDevice;
using Senswave.Devices.Api.Devices.Features.PostDevice;
using Senswave.Devices.Api.Devices.Features.PostDeviceSharings;
using Senswave.Devices.Application.Devices.Features.DeleteDevice;
using Senswave.Devices.Application.Devices.Features.DeleteDeviceSharing;
using Senswave.Devices.Application.Devices.Features.GetDevice;
using Senswave.Devices.Application.Devices.Features.GetDevices;
using Senswave.Devices.Application.Devices.Features.GetDeviceSharings;
using Senswave.Shared.Extensions;

namespace Senswave.Devices.Api.Devices.Controllers;

[ApiController]
[Route("api/devices")]
[Authorize(AuthenticationSchemes = "Identity.Bearer")]
public class DeviceController(IMediator mediator, IRequestContext context)
{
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
    public async Task<IResult> PatchBroker([FromRoute] Guid deviceId, [FromBody] PatchDeviceDto request)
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
    public async Task<IResult> DeleteWidget([FromRoute] Guid deviceId)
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

    [HttpGet("sharings/{deviceId:guid}")]
    [ProducesResponseType(typeof(IList<DeviceSharingDto>), 200)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    public async Task<IResult> GetDeviceSharings([FromRoute] Guid deviceId)
    {
        var query = new GetDeviceSharingsQuery
        {
            DeviceId = deviceId,
            UserId = context.SessionUserId
        };

        var result = await mediator.Send(query);

        if (result.IsFailure)
            return result.ToResultsDetails();

        return Results.Ok(result.Data);
    }

    [HttpPost("sharings")]
    [ProducesResponseType(201)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    public async Task<IResult> PostDeviceSharings([FromBody] PostDeviceSharingsDto postDeviceSharingsDto)
    {
        var query = postDeviceSharingsDto.ToCommand(context.SessionUserId);

        var result = await mediator.Send(query);

        if (result.IsFailure)
            return result.ToResultsDetails();

        return Results.Created();
    }

    [HttpDelete("sharings/{deviceSharing:guid}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    public async Task<IResult> DeleteDeviceSharing([FromRoute] Guid deviceSharing)
    {
        var command = new DeleteDeviceSharingCommand
        {
            UserId = context.SessionUserId,
            DeviceSharingId = deviceSharing
        };

        var result = await mediator.Send(command);

        if (result.IsFailure)
            return result.ToResultsDetails();

        return Results.NoContent();
    }
    
}
