namespace Senswave.Devices.Application.DataPoints.Features.CreateDataPoint;

public class CreateDataPointCommand : ICommand<Guid>
{
    public Guid UserId { get; set; } = Guid.Empty;

    public Guid HomeId { get; set; } = Guid.Empty;

    public string Topic { get; set; } = string.Empty;
}
