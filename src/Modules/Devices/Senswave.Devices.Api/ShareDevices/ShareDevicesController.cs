using Senswave.Shared.Extensions;
using Senswave.Abstractions.Contexts;
using Senswave.Devices.Api.ShareDevices.Features.DeleteDeviceSharings;
using Senswave.Devices.Api.ShareDevices.Features.GetDeviceSharings;
using Senswave.Devices.Api.ShareDevices.Features.SetDeviceSharings;
using Senswave.Devices.Application.ShareDevices.Features.GetDeviceSharings;

namespace Senswave.Devices.Api.ShareDevices;

[ApiController]
[Route("api/devices/sharings")]
[Authorize(AuthenticationSchemes = "Identity.Bearer")]
public class ShareDeviceController(IMediator mediator, IRequestContext context)
{
    [HttpGet]
    [ProducesResponseType(typeof(GetDeviceSharingsResponse), 200)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    public async Task<IResult> DeviceSharings([FromQuery] Guid deviceId)
    {
        var query = new GetDeviceSharingsQuery
        {
            DeviceId = deviceId,
            UserId = context.UserId
        };

        var result = await mediator.Send(query);

        if (result.IsFailure)
            return result.ToResultsDetails();

        var response = result.ToResponse();

        return Results.Ok(response);
    }

    [HttpPut]
    [ProducesResponseType(204)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    public async Task<IResult> PutDeviceSharings([FromBody] SetDeviceSharingsRequest request)
    {
        var query = request.ToCommand(context.UserId);

        var result = await mediator.Send(query);

        if (result.IsFailure)
            return result.ToResultsDetails();

        return Results.NoContent();
    }

    [HttpDelete("{deviceSharingId:guid}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    public async Task<IResult> DeleteDeviceSharing([FromRoute] Guid deviceSharingId)
    {
        var command = deviceSharingId.ToDeleteDeviceSharingsCommand(context.UserId);

        var result = await mediator.Send(command);

        if (result.IsFailure)
            return result.ToResultsDetails();

        return Results.NoContent();
    }
}
