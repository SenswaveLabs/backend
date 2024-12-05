namespace Senswave.Devices.EndTests.Dashboards.GetDashboard;

internal class DashboardDto
{
    [JsonPropertyName("id")]
    public Guid Id { get; set; }

    [JsonPropertyName("widgets")]
    public IList<WidgetDto> Widgets { get; set; }
}
