namespace Senswave.Devices.EndTests.DashboardsTests.PatchWidget;

public class PatchWidgetTestDto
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
    public PositionTestDto Position { get; set; }
}