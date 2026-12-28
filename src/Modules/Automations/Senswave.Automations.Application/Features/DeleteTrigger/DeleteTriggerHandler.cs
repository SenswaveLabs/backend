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
            return Result.Failure(DeleteTriggerErrors.AutomationTriggerNotFound);

        var canManage = await automationAccessService.CanManageHome(
            automationTrigger.Automation.HomesReference, request.UserId, DeleteTriggerErrors.AutomationTriggerNotFound, cancellationToken);

        if (canManage.IsFailure)
            return Result.Failure(canManage.Errors);

        if (automationTrigger.Automation.Triggers.Count <= 1)
            return Result.Failure(DeleteTriggerErrors.DeleteLastTrigger);

        var dbTransactionResult = await commandTriggerRepository.DeleteAutomationTrigger(automationTrigger, cancellationToken);

        if (dbTransactionResult.IsFailure)
            return Result.Failure(MapDeleteError(dbTransactionResult.Errors[0]));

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
