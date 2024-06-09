namespace Senswave.TestInfrastructure.TestFixtures.Models;

public class PostWidgetRequest
{
    [JsonPropertyName("operationId")]
    public Guid OperationId { get; set; } = Guid.Empty;

    [JsonPropertyName("dashboardId")]
    public Guid DashboardId { get; set; } = Guid.Empty;

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("icon")]
    public string Icon { get; set; } = string.Empty;

    [JsonPropertyName("widgetType")]
    public string WidgetType { get; set; } = string.Empty;

    [JsonPropertyName("widgetConfiguration")]
    public string WidgetConfiguration { get; set; } = string.Empty;

    [JsonPropertyName("position")]
    public PositionRequestModel Position { get; set; }
}

public class PositionRequestModel
{
    [JsonPropertyName("x")]
    public int X { get; set; }

    [JsonPropertyName("y")]
    public int Y { get; set; }

    [JsonPropertyName("width")]
    public int Width { get; set; }

    [JsonPropertyName("height")]
    public int Height { get; set; }
}