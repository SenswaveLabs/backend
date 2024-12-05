namespace Senswave.Devices.EndTests.Dashboards.GetDashboards;

internal class DashboardListDto
{
    [JsonPropertyName("items")]
    public IEnumerable<DashboardDto> Dashboards { get; set; } = [];
}
