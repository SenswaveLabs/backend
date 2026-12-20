namespace Senswave.TestInfrastructure.TestSetup.Models.Automations;

public class PatchAutomationRequest
{
    // Automation View
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("icon")]
    public string Icon { get; set; } = string.Empty;

    // Triggers: a non-empty list replaces all triggers
    [JsonPropertyName("triggers")]
    public IList<PostTriggerItemRequest> Triggers { get; set; } = [];

    // Conditions
    [JsonPropertyName("conditions")]
    public IList<PostConditionItemRequest> Conditions { get; set; } = [];

    // Results
    [JsonPropertyName("results")]
    public IList<PostResultItemRequest> Results { get; set; } = [];
}
