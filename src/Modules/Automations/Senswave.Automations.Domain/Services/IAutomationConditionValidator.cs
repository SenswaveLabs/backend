using Senswave.Abstractions.Resulting;
using Senswave.Automations.Domain.Entities;

namespace Senswave.Automations.Domain.Services;

public interface IAutomationConditionValidator
{
    public Task<Result<string>> Validate(IList<AutomationCondition> conditions, CancellationToken cancellationToken);
}