using Senswave.Automations.Domain.Options;
using Senswave.Automations.Domain.Repositories;
using Senswave.Automations.Domain.Services;

namespace Senswave.Automations.Application.Features.PutConditionToAutomation;

public class PutConditionHandler(
    IOptions<AutomationOptions> options,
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
            return Result.Failure(AutomationAccessErrors.AutomationNotFound);

        var canManage = await automationAccessService.CanManageHome(automation.HomesReference, request.UserId, cancellationToken);

        if (canManage.IsFailure)
            return Result.Failure(canManage.Errors);

        if (automation.Conditions.Count >= options.Value.Limits.ConditionsPerAutomation)
            return Result.Failure(PutConditionErrors.ConditionsLimitReached);

        var canActOperation = await automationAccessService.CanActDevices(
            automation.HomesReference.HomeId, [request.AutomationCondition!.OperationId], request.UserId, cancellationToken);

        if (!canActOperation)
            return Result.Failure(canActOperation.Errors);

        var prepared = await conditionService.Prepare([request.AutomationCondition], cancellationToken);

        if (prepared.IsFailure)
            return Result.Failure(prepared.Errors);

        var automationCondition = prepared.Data.Single();
        automationCondition.Automation = automation;

        var dbTransaction =
            await commandConditionRepository.AddAutomationCondition(automationCondition, cancellationToken);

        if (dbTransaction.IsFailure)
            return Result.Failure(PutConditionErrors.DatabaseError);

        return Result.Success();
    }
}
