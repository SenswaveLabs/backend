using Senswave.Automations.Application.Services;
using Senswave.Automations.Domain.Repositories;
using Senswave.Automations.Domain.Services;

namespace Senswave.Automations.Application.Features.PutTriggerToAutomation;

public class PutTriggerHandler(
    ICommandAutomationRepository commandAutomationRepository,
    IAutomationAccessService automationAccessService,
    IAutomationTriggerService triggerService,
    ICommandTriggerRepository commandTriggerRepository)
    : ICommandHandler<PutTriggerCommand>
{
    public async Task<Result> Handle(PutTriggerCommand request, CancellationToken cancellationToken)
    {
        var automation = await commandAutomationRepository.GetAutomation(request.AutomationId, cancellationToken);

        if (automation is null)
            return Result.Failure([PutTriggerErrors.AutomationNotFound]);

        if (!automationAccessService.IsOwner(automation.HomesReference, request.UserId))
            return Result.Failure([PutTriggerErrors.UserHasNoAccess]);

        var operations = TriggerOperations.Of([request.AutomationTrigger!]).ToList();
        if (operations.Count != 0)
        {
            var canActOperation = await automationAccessService.CanActDevices(operations, request.UserId, cancellationToken);

            if (canActOperation.IsFailure)
                return Result.Failure([PutTriggerErrors.UserHasNoAccess]);
        }

        // Checked before Prepare, which asks Devices for the operation and its last value.
        if (automation.Triggers.Any(x => x.OperationId == request.AutomationTrigger!.OperationId))
            return Result.Failure([PutTriggerErrors.DuplicateTrigger]);

        var prepared = await triggerService.Prepare(request.AutomationTrigger!, cancellationToken);

        if (prepared.IsFailure)
            return Result.Failure(prepared.Errors);

        var automationTrigger = prepared.Data;

        automationTrigger.Automation = automation;

        var dbTransaction = await commandTriggerRepository.AddAutomationTrigger(automationTrigger, cancellationToken);

        if (dbTransaction.IsFailure)
        {
            // The unique index catches a trigger that another request added after the check above.
            return dbTransaction.Errors.Any(x => x.Type == ErrorType.Conflict)
                ? Result.Failure([PutTriggerErrors.DuplicateTrigger])
                : Result.Failure([PutTriggerErrors.DatabaseError]);
        }

        return Result.Success();
    }
}
