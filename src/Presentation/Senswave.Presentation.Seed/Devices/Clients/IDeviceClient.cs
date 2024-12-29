using Refit;
using Senswave.Devices.Api.Devices.Features.PatchDevice;
using Senswave.Devices.Api.Devices.Features.PostDevice;

namespace Senswave.Presentation.Seed.Devices.Clients;

public interface IDeviceClient
{
    [Post("/devices")]
    Task<DeviceCreatedResponse> CreateDevice([Authorize(scheme: "Bearer")] string token, [Body] CreateDeviceRequest home);

    [Patch("/devices/{id}")]
    Task PatchDevice([Authorize(scheme: "Bearer")] string accessToken, Guid id, [Body] UpdateDeviceRequest updateDeviceRequest);
}
