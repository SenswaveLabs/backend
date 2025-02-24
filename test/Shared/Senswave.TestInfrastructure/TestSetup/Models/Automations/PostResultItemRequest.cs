namespace Senswave.TestInfrastructure.TestSetup.Models.Automations;

public class PostResultItemRequest
{
    [JsonPropertyName("operationId")]
    public Guid OperationId { get; set; } = Guid.Empty;

    [JsonPropertyName("valueToSend")]
    public string ValueToSend { get; set; } = string.Empty;
}