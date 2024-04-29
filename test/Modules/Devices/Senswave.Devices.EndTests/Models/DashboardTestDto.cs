namespace Senswave.Devices.EndTests.Models;

public class DashboardTestDto
{
    [JsonPropertyName("id")]
    public string Id { get; set; }
    
    [JsonPropertyName("name")]
    public string Name { get; set; }
    
    [JsonPropertyName("icon")]
    public string Icon { get; set; }
    
    [JsonPropertyName("columns")]
    public int Columns { get; set; }
    
    [JsonPropertyName("rows")]
    public int Rows { get; set; }
    
    [JsonPropertyName("widgets")]
    public List<WidgetTestDto> Widgets { get; set; }
}