using Senswave.Abstractions.Contexts;
using Senswave.Devices.Api.Devices.Features.CreateDevice;
using Senswave.Devices.Api.Devices.Features.DeleteDevice;
using Senswave.Devices.Api.Devices.Features.DeviceTileAction;
using Senswave.Devices.Api.Devices.Features.DisplayDevice;
using Senswave.Devices.Api.Devices.Features.DisplayDevices;
using Senswave.Devices.Api.Devices.Features.GetDevice;
using Senswave.Devices.Api.Devices.Features.UpdateDevice;
using Senswave.Devices.Application.Devices.Features.DeleteDevice;
using Senswave.Devices.Application.Devices.Features.DisplayDevice;
using Senswave.Devices.Application.Devices.Features.DisplayDevices;
using Senswave.Devices.Application.Devices.Features.GetDevice;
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
    public async Task<IResult> DeviceTileAction([FromBody] DeviceTileActionRequest request, [FromRoute] Guid deviceId)
    {
        var command = request.ToCommand(context.UserId, deviceId);

        var result = await mediator.Send(command);

        if (result.IsFailure)
            return result.ToResultsDetails();

        var response = result.ToDto();

        return Results.Ok(response);
    }

    [HttpGet("display")]
    [ProducesResponseType(typeof(DisplayDevicesResponse), 200)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    public async Task<IResult> DisplayDevices([FromQuery] Guid homeId, [FromQuery] int? page, [FromQuery] int? size)
    {
        var query = new DisplayDevicesQuery
        {
            UserId = context.UserId,
            HomeReferenceId = homeId
        };

        if (page.HasValue) 
            query.Page = page.Value;

        if (size.HasValue) 
            query.Size = size.Value;

        var result = await mediator.Send(query);

        if (result.IsFailure)
            return result.ToResultsDetails();

        var response = result.ToResponse();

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
            UserId = context.UserId,
            DeviceId = deviceId
        };

        var result = await mediator.Send(query);

        if (result.IsFailure)
            return result.ToResultsDetails();

        var response = result.ToDto();

        return Results.Ok(response);
    }

    [HttpGet("{deviceId:guid}")]
    [ProducesResponseType(typeof(DeviceDto), 200)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    public async Task<IResult> GetDevice([FromRoute] Guid deviceId)
    {
        var query = new GetDeviceQuery
        {
            DeviceId = deviceId,
            UserId = context.UserId
        };

        var result = await mediator.Send(query);

        if (result.IsFailure)
            return result.ToResultsDetails();

        var data = result.ToResponse();

        return Results.Ok(data);
    }

    [HttpPost]
    [ProducesResponseType(typeof(DeviceCreatedResponse), 201)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    public async Task<IResult> CreateDevice([FromBody] CreateDeviceRequest request)
    {
        var command = request.ToCommand(context.UserId);

        var result = await mediator.Send(command);

        if (result.IsFailure)
            return result.ToResultsDetails();

        var response = result.ToDeviceCreatedResponse();

        return Results.Created($"/{result.Data.Id}", response);
    }

    [HttpPatch("{deviceId:guid}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 409)]
    public async Task<IResult> UpdateDevice([FromRoute] Guid deviceId, [FromBody] UpdateDeviceRequest request)
    {
        var command = request.ToCommand(context.UserId, deviceId);

        var response = await mediator.Send(command);

        if (response.IsFailure)
            return response.ToResultsDetails();
        
        return Results.NoContent();
    }

    [HttpDelete("{deviceId:guid}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    public async Task<IResult> DeleteDevice([FromRoute] Guid deviceId)
    {
        var command = deviceId.ToDeleteDeviceCommand(context.UserId);

        var response = await mediator.Send(command);

        if (response.IsFailure)
            return response.ToResultsDetails();

        return Results.NoContent();
    }
}
