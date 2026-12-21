using Senswave.Automations.Domain.Repositories;
using Senswave.Automations.Domain.Services;

namespace Senswave.Automations.Application.Features.PutConditionToAutomation;

public class PutConditionHandler(
    ICommandAutomationRepository commandAutomationRepository,
    IAutomationAccessService automationAccessService,
    IAutomationConditionService conditionService,
    ICommandConditionRepository commandConditionRepository)
    : ICommandHandler<PutConditionCommand>
{
    public async Task<Result> Handle(PutConditionCommand request, CancellationToken cancellationToken)
    {
        var automation = await commandAutomationRepository.GetAutomation(request.AutomationId, cancellationToken);

        if (automation is null)
            return Result.Failure([PutConditionErrors.AutomationNotFound]);

        var canManage = await automationAccessService.CanManageHome(automation.HomesReference, request.UserId, cancellationToken);

        if (canManage.IsFailure)
            return Result.Failure([PutConditionErrors.UserHasNoAccess]);

        var canActOperation =
            await automationAccessService.CanActDevices([request.AutomationCondition!.OperationId], request.UserId, cancellationToken);

        if (!canActOperation)
            return Result.Failure([PutConditionErrors.UserHasNoAccess]);

        var prepared = await conditionService.Prepare(request.AutomationCondition, cancellationToken);

        if (prepared.IsFailure)
            return Result.Failure(prepared.Errors);

        var automationCondition = prepared.Data;
        automationCondition.Automation = automation;

        var dbTransaction =
            await commandConditionRepository.AddAutomationCondition(automationCondition, cancellationToken);

        if (dbTransaction.IsFailure)
            return Result.Failure([PutConditionErrors.DatabaseError]);

        return Result.Success();
    }
}
