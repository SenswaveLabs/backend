namespace Senswave.Devices.Application.Operations.Features.GetDataPoints;

public static class GetDataPointsErrors
{
    public static Error DeviceNotFound => Error.NotFound("DeviceNotFound", "Device not found");

    public static Error DataPointsNotLoaded
        => Error.ServerError("DataPointsNotLoaded", "Failed to load data points of the home data source");
}
