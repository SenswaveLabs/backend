using Senswave.Automations.Domain.Entities;
using Senswave.Automations.Domain.Options;

namespace Senswave.Automations.Application.Models;

public class AutomationModel
{
    public Guid Id { get; set; } = Guid.Empty;

    public Guid HomeId { get; set; } = Guid.Empty;

    public string Name { get; set; } = string.Empty;
    public string Icon { get; set; } = string.Empty;

    public bool IsEnabled { get; set; } = false;

    public ReviewModel Review { get; set; } = new();

    public DateTime? LastTriggeredAtUtc { get; set; }

    public RunLimitsModel RunLimits { get; set; } = new();

    public IList<TriggerModel> Triggers { get; set; } = [];

    public IList<ConditionModel> Conditions { get; set; } = [];

    public IList<ResultModel> Results { get; set; } = [];

    public static AutomationModel ToDto(
        Automation automation, IDictionary<Guid, string> operationIdToOperationName, LimitsOptions limits, DateTime nowUtc) => new()
        {
            Id = automation.Id,
            HomeId = automation.HomesReference.HomeId,
            Name = automation.Name,
            Icon = automation.Icon,

            IsEnabled = automation.IsEnabled,
            Review = ReviewModel.ToDto(automation.Review),
            LastTriggeredAtUtc = automation.RunState.LastTriggeredAtUtc,
            RunLimits = RunLimitsModel.ToDto(automation, limits, nowUtc),

            Triggers = automation.Triggers
                .Select(x => TriggerModel.ToDto(x, operationIdToOperationName))
                .ToList(),
            Conditions = automation.Conditions
                .Select(x => ConditionModel.ToDto(x, operationIdToOperationName))
                .ToList(),
            Results = automation.Results
                .Select(x => ResultModel.ToDto(x, operationIdToOperationName))
                .ToList()
        };
}
