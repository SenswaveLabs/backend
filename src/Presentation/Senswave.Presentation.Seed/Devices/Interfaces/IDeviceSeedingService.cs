using Senswave.Abstractions.Resulting;

namespace Senswave.Presentation.Seed.Devices.Interfaces;

public interface IDeviceSeedingService
{
    Task<Result> SeedPicoController(string accessToken, Guid homeId, Guid? roomId);

    Task<Result> SeedDetector(string accessToken, Guid homeId);

    Task<Result> SeedEmptyDevice(string accessToken, Guid homeId);

    Task<Result> SeedPlantMonitor(string accessToken, Guid homeId);
}
