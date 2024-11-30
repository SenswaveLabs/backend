namespace Senswave.Automations.Application.Features.GetAutomations.AutomationDto;

public class ConditionDto
{
    public Guid OperationId { get; set; } = Guid.Empty;
    public string OperationName { get; set; } = string.Empty;

    public string ConditionType { get; set; } = string.Empty;
    public string ConditionConfiguration { get; set; } = string.Empty;
}