using Refit;
using Senswave.Devices.Api.Devices.Features.CreateDevice;
using Senswave.Devices.Api.Devices.Features.UpdateDevice;

namespace Senswave.Presentation.Seed.Devices.Clients;

public interface IDeviceClient
{
    [Post("/devices")]
    Task<DeviceCreatedResponse> CreateDevice([Authorize(scheme: "Bearer")] string token, [Body] CreateDeviceRequest home);

    [Patch("/devices/{id}")]
    Task PatchDevice([Authorize(scheme: "Bearer")] string accessToken, Guid id, [Body] UpdateDeviceRequest updateDeviceRequest);
}
