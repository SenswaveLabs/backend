using Senswave.Automations.Domain.Entities;

namespace Senswave.Automations.Domain.Services;

public interface IAutomationOperationsService
{
    Task<List<Automation>> RemoveOperations(IReadOnlyDictionary<Guid, string> deletedOperations, CancellationToken cancellationToken);
}
