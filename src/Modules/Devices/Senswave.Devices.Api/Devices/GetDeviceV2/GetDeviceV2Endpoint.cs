using Senswave.Devices.Application.Devices.Features.GetDeviceV2;

namespace Senswave.Devices.Api.Devices.GetDeviceV2;

internal sealed class GetDeviceV2Endpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app)
    {
        app.MapGet("devices/{deviceId:guid}", GetDeviceV2)
            .MapToApiVersion(2)
            .WithTags(DevicesModule.DevicesTag)
            .WithGroupName(DevicesModule.GroupName)
            .Produces<DeviceV2Response>(200)
            .Produces(401)
            .Produces<ErrorProblemDetails>(404)
            .Produces<ErrorProblemDetails>(400);
    }

    [Authorize(AuthenticationSchemes = "Identity.Bearer")]
    private async Task<IResult> GetDeviceV2([FromRoute] Guid deviceId, IMediator mediator, IRequestContext context)
    {
        var query = new GetDeviceV2Query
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
}
