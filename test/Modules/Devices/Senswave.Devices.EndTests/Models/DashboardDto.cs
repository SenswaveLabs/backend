namespace Senswave.Devices.EndTests.Models;

internal class DashboardDto
{
    [JsonPropertyName("id")]
    public Guid Id { get; set; }

    [JsonPropertyName("widgets")]
    public IList<WidgetDto> Widgets { get; set; }
}
