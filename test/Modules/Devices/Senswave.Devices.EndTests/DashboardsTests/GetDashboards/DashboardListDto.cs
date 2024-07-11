namespace Senswave.Devices.EndTests.DashboardsTests.GetDashboards;

internal class DashboardListDto
{
    [JsonPropertyName("items")]
    public IEnumerable<DashboardDto> Dashboards { get; set; } = [];
}
