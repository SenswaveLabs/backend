namespace Senswave.TestInfrastructure.TestSetup.Models;

public class PostConditionItemRequest
{
    [JsonPropertyName("operationId")]
    public Guid OperationId { get; set; } = Guid.Empty;
    
    [JsonPropertyName("conditionType")]
    public string ConditionType { get; set; } = string.Empty;

    [JsonPropertyName("conditionConfiguration")]
    public string ConditionConfiguration { get; set; } = string.Empty;
}