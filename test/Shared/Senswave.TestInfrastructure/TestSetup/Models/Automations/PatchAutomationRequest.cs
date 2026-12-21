namespace Senswave.TestInfrastructure.TestSetup.Models.Automations;

public class PatchAutomationRequest
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("icon")]
    public string Icon { get; set; } = string.Empty;
}
