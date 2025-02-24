namespace Senswave.TestInfrastructure.TestSetup.Models.Devices;

public class DeviceTileResponse
{
    [JsonPropertyName("type")]
    public string Type { get; set; } = string.Empty;
    [JsonPropertyName("operationId")]
    public string OperationId { get; set; } = string.Empty;
    [JsonPropertyName("configuration")]
    public string Configuration { get; set; } = string.Empty;
}
