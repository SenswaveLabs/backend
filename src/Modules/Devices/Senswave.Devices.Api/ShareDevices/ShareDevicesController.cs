using Senswave.Shared.Extensions;
using Senswave.Abstractions.Contexts;
using Senswave.Devices.Api.Devices.Extensions;
using Senswave.Devices.Api.ShareDevices.Extensions;
using Senswave.Devices.Application.ShareDevices.Features.DeleteDeviceSharing;
using Senswave.Devices.Api.ShareDevices.Features.DeviceSharings;
using Senswave.Devices.Application.ShareDevices.Features.DeviceSharings;
using Senswave.Devices.Api.ShareDevices.Features.PutDeviceSharings;

namespace Senswave.Devices.Api.ShareDevices;

[ApiController]
[Route("api/devices/sharings")]
[Authorize(AuthenticationSchemes = "Identity.Bearer")]
public class ShareDeviceController(IMediator mediator, IRequestContext context)
{
    [HttpGet]
    [ProducesResponseType(typeof(DeviceSharingList), 200)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    public async Task<IResult> DeviceSharings([FromQuery] Guid deviceId)
    {
        var query = new DeviceSharingsQuery
        {
            DeviceId = deviceId,
            UserId = context.SessionUserId
        };

        var result = await mediator.Send(query);

        if (result.IsFailure)
            return result.ToResultsDetails();

        var response = new DeviceSharingList
        {
            Items = result.Data
                .Select(x => x.ToListItem())
                .ToList()
        };

        return Results.Ok(response);
    }

    [HttpPut]
    [ProducesResponseType(201)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    public async Task<IResult> PutDeviceSharings([FromBody] PutDeviceSharingsDto postDeviceSharingsDto)
    {
        var query = postDeviceSharingsDto.ToCommand(context.SessionUserId);

        var result = await mediator.Send(query);

        if (result.IsFailure)
            return result.ToResultsDetails();

        return Results.NoContent();
    }

    [HttpDelete("{deviceSharing:guid}")]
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
