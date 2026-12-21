namespace Senswave.TestInfrastructure.TestSetup.Models.Automations;

public class CreateAutomationRequest
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("icon")]
    public string Icon { get; set; } = string.Empty;

    [JsonPropertyName("homeId")]
    public Guid HomeId { get; set; } = Guid.Empty;

    [JsonPropertyName("triggers")]
    public IList<PostTriggerItemRequest> Triggers { get; set; } = [];

    [JsonPropertyName("conditions")]
    public IList<PostConditionItemRequest> Conditions { get; set; } = [];

    [JsonPropertyName("results")]
    public IList<PostResultItemRequest> Results { get; set; } = [];
}
