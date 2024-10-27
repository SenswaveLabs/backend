namespace Senswave.TestInfrastructure.TestSetup.Models;

public class AssignOperationToDeviceRequest
{
    [JsonPropertyName("operationId")]
    public string OperationId { get; set; } = string.Empty;
    [JsonPropertyName("type")]
    public string Type { get; set; } = string.Empty;
    [JsonPropertyName("configuration")]
    public string Configuration { get; set; } = string.Empty;
}
