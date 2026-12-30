namespace Senswave.Devices.Api.DataPoints.GetDataPoint;

public class GetDataPointResponse
{
    public Guid Id { get; set; } = Guid.Empty;

    public string Topic { get; set; } = string.Empty;

    public Guid DataSourceId { get; set; } = Guid.Empty;

    public Guid? DeviceId { get; set; }
}
