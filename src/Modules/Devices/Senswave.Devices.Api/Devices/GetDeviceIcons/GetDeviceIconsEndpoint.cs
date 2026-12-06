using Senswave.Devices.Application.Devices.Features.GetDeviceIcons;

namespace Senswave.Devices.Api.Devices.GetDeviceIcons;

internal sealed class GetDeviceIconsEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app)
    {
        app.MapGet("devices/icons", GetIcons)
            .MapToApiVersion(1)
            .WithTags(DevicesModule.DevicesTag)
            .WithGroupName(DevicesModule.GroupName)
            .Produces<IReadOnlyList<DeviceIconResponse>>(200)
            .Produces(401);
    }

    [Authorize(AuthenticationSchemes = "Identity.Bearer")]
    private async Task<IResult> GetIcons(IMediator mediator, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetDeviceIconsQuery(), cancellationToken);
        return result.IsFailure
            ? result.ToResultsDetails()
            : Results.Ok(result.Data.Select(key => new DeviceIconResponse(key, $"icons.devices.{key}")).ToArray());
    }
}
