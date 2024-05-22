namespace Senswave.Devices.EndTests.DashboardsTests.PatchDashboard;

public class PatchDashboardTestDto
{
    [JsonPropertyName("deviceId")]
    public Guid DeviceId { get; set; } = Guid.Empty;
    
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("icon")]
    public string Icon { get; set; } = string.Empty;
    
    [JsonPropertyName("columns")]
    public int Columns { get; set; }
}