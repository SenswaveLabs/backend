using Senswave.Automations.Domain.Repositories;
using Senswave.Automations.Domain.Services;

namespace Senswave.Automations.Application.Features.DeleteTrigger;

public class DeleteTriggerHandler(
    ICommandTriggerRepository commandTriggerRepository,
    IAutomationAccessService automationAccessService)
    : ICommandHandler<DeleteTriggerCommand>
{
    public async Task<Result> Handle(DeleteTriggerCommand request, CancellationToken cancellationToken)
    {
        var automationTrigger = await commandTriggerRepository.GetAutomationTrigger(request.TriggerId, cancellationToken);

        if (automationTrigger is null)
            return Result.Failure([DeleteTriggerErrors.AutomationTriggerNotFound]);

        if (!automationAccessService.IsOwner(automationTrigger.Automation.HomesReference, request.UserId))
            return Result.Failure([DeleteTriggerErrors.AutomationTriggerNotFound]);

        // Without a trigger the automation would never run. The repository checks again under a lock;
        // this check only answers early.
        if (automationTrigger.Automation.Triggers.Count <= 1)
            return Result.Failure([DeleteTriggerErrors.DeleteLastTrigger]);

        var dbTransactionResult = await commandTriggerRepository.DeleteAutomationTrigger(automationTrigger, cancellationToken);

        if (dbTransactionResult.IsFailure)
            return Result.Failure([MapDeleteError(dbTransactionResult.Errors[0])]);

        return Result.Success();
    }

    private static Error MapDeleteError(Error error)
    {
        if (error.Code == DeleteTriggerErrors.DeleteLastTrigger.Code)
            return DeleteTriggerErrors.DeleteLastTrigger;

        if (error.Code == DeleteTriggerErrors.AutomationTriggerNotFound.Code)
            return DeleteTriggerErrors.AutomationTriggerNotFound;

        return DeleteTriggerErrors.CanNotDeleteTrigger;
    }
}
