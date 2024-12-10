using Senswave.Automations.Domain.Entities;

namespace Senswave.Automations.Application.Features.AutomationDto;

public class AutomationDto
{
    public Guid Id { get; set; } = Guid.Empty;
    
    public Guid HomeId { get; set; } = Guid.Empty;

    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Icon { get; set; } = string.Empty;

    public string ConditionConnector { get; set; } = string.Empty;
    public bool IsEnabled { get; set; } = false;

    public IList<ConditionDto> Conditions { get; set; } = [];

    public IList<ResultDto> Results { get; set; } = [];
    
    public static AutomationDto ToDto(Automation automation, IDictionary<Guid, string> operationIdToOperationName)
        => new AutomationDto
        {
            Id = automation.Id,
            HomeId = automation.HomesReferenceId,
            Name = automation.View.Name,
            Description = automation.View.Description,
            Icon = automation.View.Icon,

            ConditionConnector = automation.ConditionsConnector.ToString(),
            IsEnabled = automation.IsEnabled,
            
            Conditions = automation.Conditions
                .Select(x => ConditionDto.ToDto(x, operationIdToOperationName))
                .ToList(),
            Results = automation.Results
                .Select(x => ResultDto.ToDto(x, operationIdToOperationName))
                .ToList()
        };
}