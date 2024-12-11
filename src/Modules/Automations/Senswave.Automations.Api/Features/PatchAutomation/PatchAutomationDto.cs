using Senswave.Automations.Api.Features.PostAutomation;

namespace Senswave.Automations.Api.Features.PatchAutomation;

public class PatchAutomationDto
{
    // Automation View
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Icon { get; set; } = string.Empty;
    
    // Can be either "And" or "Or"
    public string ConditionConnector { get; set; } = string.Empty;
    
    // Conditions
    public IList<PostConditionItemDto> Conditions {get; set; } = [];
    
    // Results
    public IList<PostResultItemDto> Results { get; set; } = [];
}