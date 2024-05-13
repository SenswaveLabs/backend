namespace Senswave.Devices.EndTests.OperationsTests.PostOperation;

public class PostOperationTestDto
{
    [JsonPropertyName("homeId")]
    public Guid HomeId { get; set; } = Guid.Empty;
    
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