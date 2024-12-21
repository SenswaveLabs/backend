using Senswave.Automations.Api.Features.PostAutomation;

namespace Senswave.Automations.Api.Features.PatchAutomation;

public class PatchAutomationDto
{
    public string Name { get; set; } = string.Empty;
    public string Icon { get; set; } = string.Empty;
    
    public string ConditionConnector { get; set; } = string.Empty;
    
    public IList<PostConditionItemDto> Conditions {get; set; } = [];
    public IList<PostResultItemDto> Results { get; set; } = [];
}