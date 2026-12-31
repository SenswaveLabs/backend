namespace Senswave.Devices.Application.DataPoints.Features.CreateDataPoint;

public static class CreateDataPointErrors
{
    public static Error BrokerNotFound
        => Error.NotFound("BrokerNotFound", "Home does not have default broker");
}
