namespace Senswave.Devices.EndTests.OperationsTests.PatchOperation;

public class PatchOperationTestDto
{
    [JsonPropertyName("deviceId")]
    public Guid DeviceId { get; set; } = Guid.Empty;
    
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;
    
    [JsonPropertyName("isJsonMatch")]
    public bool IsJsonMatch { get; set; }
    
    [JsonPropertyName("operationType")]
    public string OperationType { get; set; } = string.Empty;
    
    [JsonPropertyName("operationConfiguration")]
    public string OperationConfiguration { get; set; } = string.Empty;

    [JsonPropertyName("topic")]
    public string Topic { get; set; } = string.Empty;
}