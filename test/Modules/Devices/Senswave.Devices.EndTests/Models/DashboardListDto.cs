namespace Senswave.Devices.EndTests.Models;

internal class DashboardListDto
{
    [JsonPropertyName("items")]
    public IEnumerable<SingleDashboardDto> Dashboards { get; set; } = [];
}
