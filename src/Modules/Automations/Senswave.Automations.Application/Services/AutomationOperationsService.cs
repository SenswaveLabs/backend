using Senswave.Automations.Domain.Entities;
using Senswave.Automations.Domain.Repositories;
using Senswave.Automations.Domain.Services;

namespace Senswave.Automations.Application.Services;

internal sealed class AutomationOperationsService(
    IQueryAutomationRepository queryRepository,
    IAutomationUnitOfWork unitOfWork,
    ILogger<AutomationOperationsService> logger) : IAutomationOperationsService
{
    public async Task<List<Automation>> RemoveOperations(
        IReadOnlyDictionary<Guid, string> deletedOperations, CancellationToken cancellationToken)
    {
        // Two deletes can share automations. Both lock them in the order of this list, so they cannot deadlock.
        var automationIds = await queryRepository.GetAutomationIdsByOperations([.. deletedOperations.Keys], cancellationToken);

        var changed = new List<Automation>();

        await using var transaction = await unitOfWork.Begin(cancellationToken);

        foreach (var automationId in automationIds)
        {
            var locked = await unitOfWork.LockAutomation(automationId, cancellationToken);

            if (locked.IsFailure)
            {
                logger.LogDebug("[AutomationId: {AutomationId}] Automation no longer exists, skipping.", automationId);
                continue;
            }

            if (locked.Data.RemoveOperations(deletedOperations))
                changed.Add(locked.Data);
        }

        await unitOfWork.Save(cancellationToken);
        await transaction.Commit(cancellationToken);

        return changed;
    }
}
