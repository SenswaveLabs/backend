using Senswave.Devices.Domain.Devices.Enums;
using Senswave.Devices.Domain.Devices.Services;

namespace Senswave.Devices.Application.Devices.Services;

public class DeviceTileValidator : IDeviceTileValidator
{
    #region Errors

    private static readonly Error InvalidDeviceTileType = Error.Failure("InvalidDeviceTileType");

    #endregion

    public Task<Result<string>> Validate(DeviceTileType operationType, string configuration)
    => operationType switch
    {
        DeviceTileType.None => Task.FromResult(Result<string>.Success("{}")),
        DeviceTileType.Switch => Task.FromResult(Result<string>.Success("{}")),
        _ => Task.FromResult(Result<string>.Failure([InvalidDeviceTileType]))
    };
}
