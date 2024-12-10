namespace Senswave.TestInfrastructure.TestSetup.Models;

public class EnableAutomationRequest
{
    [JsonPropertyName("isEnabled")]
    public bool IsEnabled { get; set; }
}