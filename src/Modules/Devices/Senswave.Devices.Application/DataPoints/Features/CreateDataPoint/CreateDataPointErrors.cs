namespace Senswave.Devices.Application.DataPoints.Features.CreateDataPoint;

public static class CreateDataPointErrors
{
    public static Error BrokerNotFound
        => Error.NotFound("BrokerNotFound", "Home has no data source. Create a data source and link it to the home first.");
}
