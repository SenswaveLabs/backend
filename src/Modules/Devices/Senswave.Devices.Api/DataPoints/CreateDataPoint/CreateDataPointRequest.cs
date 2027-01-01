namespace Senswave.Devices.Api.DataPoints.CreateDataPoint;

public class CreateDataPointRequest
{
    public Guid HomeId { get; set; } = Guid.Empty;

    public string Topic { get; set; } = string.Empty;
}
