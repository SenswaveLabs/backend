using Senswave.Automations.Domain.Extensions;
using Senswave.Automations.Domain.Options;
using Senswave.Automations.Domain.Repositories;
using Senswave.Automations.Domain.Services;

namespace Senswave.Automations.Application.Features.PutTriggerToAutomation;

public class PutTriggerHandler(
    IOptions<AutomationOptions> options,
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
            return Result.Failure(AutomationAccessErrors.AutomationNotFound);

        var canManage = await automationAccessService.CanManageHome(automation.HomesReference, request.UserId, cancellationToken);

        if (canManage.IsFailure)
            return Result.Failure(canManage.Errors);

        if (automation.Triggers.Count >= options.Value.Limits.TriggersPerAutomation)
            return Result.Failure(PutTriggerErrors.TriggersLimitReached);

        var operations = new[] { request.AutomationTrigger! }.OperationIds().ToList();
        if (operations.Count != 0)
        {
            var canActOperation = await automationAccessService.CanActDevices(
                automation.HomesReference.HomeId, operations, request.UserId, cancellationToken);

            if (canActOperation.IsFailure)
                return Result.Failure(canActOperation.Errors);
        }

        if (automation.Triggers.Any(x => x.OperationId == request.AutomationTrigger!.OperationId))
            return Result.Failure(PutTriggerErrors.DuplicateTrigger);

        var prepared = await triggerService.Prepare([request.AutomationTrigger!], cancellationToken);

        if (prepared.IsFailure)
            return Result.Failure(prepared.Errors);

        var automationTrigger = prepared.Data.Single();

        automationTrigger.Automation = automation;

        var dbTransaction = await commandTriggerRepository.AddAutomationTrigger(automationTrigger, cancellationToken);

        if (dbTransaction.IsFailure)
        {
            return dbTransaction.Errors.Any(x => x.Type == ErrorType.Conflict)
                ? Result.Failure(PutTriggerErrors.DuplicateTrigger)
                : Result.Failure(PutTriggerErrors.DatabaseError);
        }

        return Result.Success();
    }
}
