namespace Senswave.Devices.Application.DataPoints.Features.GetDataPoint;

public class DataPointModel
{
    public Guid Id { get; set; }

    public string Topic { get; set; } = string.Empty;

    public Guid DataSourceId { get; set; }

    public Guid? DeviceId { get; set; }
}
