namespace Senswave.Automations.Api.Features.CreateAutomation;

public class ConditionDto
{
    public Guid OperationId { get; set; } = Guid.Empty;

    // Can be Boolean, Numeric or Texr
    public string ConditionType { get; set; } = string.Empty;

    public string ConditionConfiguration { get; set; } = string.Empty;
}