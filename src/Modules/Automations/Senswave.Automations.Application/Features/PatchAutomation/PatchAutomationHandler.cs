using Microsoft.Extensions.Logging;
using Senswave.Abstractions.Handlers;
using Senswave.Abstractions.Resulting;
using Senswave.Automations.Domain.Enums;
using Senswave.Automations.Domain.Repositories;
using Senswave.Automations.Domain.Services;

namespace Senswave.Automations.Application.Features.PatchAutomation;

public class PatchAutomationHandler(
    IAutomationConditionValidator conditionValidator,
    ICommandAutomationRepository commandAutomationRepository,
    IAutomationAccessService accessService,
    ILogger<PatchAutomationHandler> logger) : ICommandHandler<PatchAutomationCommand>
{
    public async Task<Result> Handle(PatchAutomationCommand request, CancellationToken cancellationToken)
    {
        var automation = await commandAutomationRepository
            .GetAutomation(request.AutomationId, cancellationToken);

        if (automation == null)
            return Result.Failure(PatchAutomationErrors.AutomationNotFound);
        
        var homeAccess = await accessService
            .CanManageHome(automation.HomesReferenceId, request.UserId, cancellationToken);
        
        if (homeAccess.IsFailure)
            return Result.Failure(PatchAutomationErrors.AccessDenied);
        
        var oldConditionOperation =  automation.Conditions.Select(x => x.OperationId).ToList();
        var conditionOperations = request.Conditions.Select(x => x.OperationId).ToList();
        var oldResultOperations = automation.Results.Select(x => x.OperationId).ToList();
        var resultOperations = request.Results.Select(x => x.OperationId).ToList();
        var allOperations = conditionOperations
            .Concat(resultOperations)
            .Concat(oldConditionOperation)
            .Concat(oldResultOperations)
            .ToList();

        if (allOperations.Count != 0)
        {
            var deviceAccess = await accessService.CanActDevices(allOperations, request.UserId,
                cancellationToken);

            if (deviceAccess.IsFailure)
                return Result.Failure(PatchAutomationErrors.AccessDenied);
        }

        if (request.Conditions.Count != 0)
        {
            var isOk = await conditionValidator.Validate(request.Conditions, cancellationToken);
            if (isOk.IsFailure)
                return Result.Failure(PatchAutomationErrors.ConditionConfigurationValidationError);

            automation.Conditions = request.Conditions;
        }

        if (request.Results.Count != 0)
            automation.Results = request.Results;

        if (request.Name != string.Empty)
            automation.Name = request.Name;

        if (request.Icon != string.Empty)
            automation.Icon = request.Icon;

        if (request.ConditionConnector != AutomationConditionConnector.Empty)
            automation.ConditionsConnector = request.ConditionConnector;

        // TODO: Redis Lock
        // TODO: Verify nodes using graphs

        var updateResult = await commandAutomationRepository.UpdateAutomation(automation, cancellationToken);

        if (updateResult.IsFailure)
            return Result.Failure(PatchAutomationErrors.AutomationUpdateFailed);

        logger.LogInformation("[Automation: {automationId}] Automation updated.", automation.Id);

        return Result.Success();
    }
}