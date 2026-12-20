using Senswave.Automations.Application.Services;
using Senswave.Automations.Domain.Entities;
using Senswave.Automations.Domain.Repositories;
using Senswave.Automations.Domain.Services;

namespace Senswave.Automations.Application.Features.UpdateAutomation;

public class UpdateAutomationHandler(
    ICommandAutomationRepository commandAutomationRepository,
    IAutomationAccessService accessService,
    IAutomationTriggerService triggerService,
    IAutomationConditionService conditionService,
    IAutomationResultService resultService,
    ILogger<UpdateAutomationHandler> logger) : ICommandHandler<UpdateAutomationCommand>
{
    public async Task<Result> Handle(UpdateAutomationCommand request, CancellationToken cancellationToken)
    {
        var automation = await commandAutomationRepository
            .GetAutomation(request.AutomationId, cancellationToken);

        if (automation == null)
            return Result.Failure(UpdateAutomationErrors.AutomationNotFound);

        var homeAccess = await accessService
            .CanManageHome(automation.HomesReference, request.UserId, cancellationToken);

        if (homeAccess.IsFailure)
            return Result.Failure(UpdateAutomationErrors.AccessDenied);

        var oldConditionOperation = automation.Conditions.Select(x => x.OperationId).ToList();
        var conditionOperations = request.Conditions.Select(x => x.OperationId).ToList();
        var oldResultOperations = automation.Results
            .Where(x => x.OperationId.HasValue)
            .Select(x => x.OperationId!.Value)
            .ToList();
        var resultOperations = request.Results
            .Where(x => x.OperationId.HasValue)
            .Select(x => x.OperationId!.Value)
            .ToList();
        var allOperations = conditionOperations
            .Concat(resultOperations)
            .Concat(TriggerOperations.Of(request.Triggers))
            .Concat(TriggerOperations.Of(automation.Triggers))
            .Concat(oldConditionOperation)
            .Concat(oldResultOperations)
            .ToList();

        if (allOperations.Count != 0)
        {
            var deviceAccess = await accessService.CanActDevices(allOperations, request.UserId,
                cancellationToken);

            if (deviceAccess.IsFailure)
                return Result.Failure(UpdateAutomationErrors.AccessDenied);
        }

        if (request.Triggers.Count != 0)
        {
            var triggers = new List<AutomationTrigger>();
            foreach (var draft in request.Triggers)
            {
                var prepared = await triggerService.Prepare(draft, cancellationToken);
                if (prepared.IsFailure)
                    return Result.Failure(prepared.Errors);

                triggers.Add(prepared.Data);
            }

            automation.Triggers = triggers;
        }

        if (request.Conditions.Count != 0)
        {
            var conditions = new List<AutomationCondition>();
            foreach (var draft in request.Conditions)
            {
                var prepared = await conditionService.Prepare(draft, cancellationToken);
                if (prepared.IsFailure)
                    return Result.Failure(prepared.Errors);

                conditions.Add(prepared.Data);
            }

            automation.Conditions = conditions;
        }

        if (request.Results.Count != 0)
        {
            var results = new List<AutomationResult>();
            foreach (var draft in request.Results)
            {
                var prepared = await resultService.Prepare(draft, cancellationToken);
                if (prepared.IsFailure)
                    return Result.Failure(prepared.Errors);

                results.Add(prepared.Data);
            }

            automation.Results = results;
        }

        if (request.Name != string.Empty)
            automation.Name = request.Name;

        if (request.Icon != string.Empty)
            automation.Icon = request.Icon;

        // TODO: Redis Lock
        // TODO: Verify nodes using graphs

        var updateResult = await commandAutomationRepository.UpdateAutomation(automation, cancellationToken);

        if (updateResult.IsFailure)
            return Result.Failure(UpdateAutomationErrors.AutomationUpdateFailed);

        logger.LogInformation("[Automation: {automationId}] Automation updated.", automation.Id);

        return Result.Success();
    }
}
