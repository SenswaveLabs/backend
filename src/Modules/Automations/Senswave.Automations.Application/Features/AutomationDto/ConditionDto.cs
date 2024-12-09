using Senswave.Automations.Domain.ValueObjects;

namespace Senswave.Automations.Application.Features.AutomationDto;

public class ConditionDto
{
    public Guid OperationId { get; set; } = Guid.Empty;
    public string OperationName { get; set; } = string.Empty;

    public string ConditionType { get; set; } = string.Empty;
    public string ConditionConfiguration { get; set; } = string.Empty;
    
    
    public static ConditionDto ToDto(AutomationCondition condition, IDictionary<Guid, string> operationIdToOperationName)
        => new ConditionDto
        {
            OperationId = condition.OperationId,
            OperationName = operationIdToOperationName[condition.OperationId],
            ConditionType = condition.ConditionType.ToString(),
            ConditionConfiguration = condition.ConditionConfiguration.RootElement.ToString()
        };
}