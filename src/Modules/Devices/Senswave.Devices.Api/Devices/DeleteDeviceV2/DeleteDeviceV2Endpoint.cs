using Senswave.Devices.Application.Devices.Features.DeleteDeviceV2;

namespace Senswave.Devices.Api.Devices.DeleteDeviceV2;

internal sealed class DeleteDeviceV2Endpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app)
    {
        app.MapDelete("devices/{deviceId:guid}", DeleteDeviceV2)
            .MapToApiVersion(2)
            .WithTags(DevicesModule.DevicesTag)
            .WithGroupName(DevicesModule.GroupName)
            .Produces(204)
            .Produces(401)
            .Produces<ErrorProblemDetails>(400)
            .Produces<ErrorProblemDetails>(404);
    }

    [Authorize(AuthenticationSchemes = "Identity.Bearer")]
    private async Task<IResult> DeleteDeviceV2([FromRoute] Guid deviceId, IMediator mediator, IRequestContext context)
    {
        var command = new DeleteDeviceV2Command
        {
            DeviceId = deviceId,
            UserId = context.UserId
        };

        var result = await mediator.Send(command);

        if (result.IsFailure)
            return result.ToResultsDetails();

        return Results.NoContent();
    }
}
