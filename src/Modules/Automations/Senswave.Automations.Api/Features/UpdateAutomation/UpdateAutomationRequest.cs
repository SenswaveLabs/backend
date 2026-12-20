using Senswave.Automations.Api.Features.CreateAutomation;

namespace Senswave.Automations.Api.Features.UpdateAutomation;

public class UpdateAutomationRequest
{
    public string Name { get; set; } = string.Empty;
    public string Icon { get; set; } = string.Empty;

    /// <summary>A non-empty list replaces all triggers of the automation.</summary>
    public IList<TriggerDto> Triggers { get; set; } = [];

    public IList<ConditionDto> Conditions { get; set; } = [];
    public IList<ResultDto> Results { get; set; } = [];
}
