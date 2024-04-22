namespace Senswave.Devices.Api.Dashboards.Contracts.GetDashboard;

public class OperationDTO
{
    public Guid Id { get; set; }
    public string Type { get; set; }
    public string Value { get; set; }
    public DateTime ProcessedAtUtc { get; set; }
}
