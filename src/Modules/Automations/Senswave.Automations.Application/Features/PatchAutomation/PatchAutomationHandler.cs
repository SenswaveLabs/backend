using Senswave.Abstractions.Handlers;
using Senswave.Abstractions.Resulting;
using Senswave.Automations.Domain.Enums;
using Senswave.Automations.Domain.Repositories;
using Senswave.Automations.Domain.Services;
using Senswave.Automations.Domain.ValueObjects;

namespace Senswave.Automations.Application.Features.PatchAutomation;

public class PatchAutomationHandler(
    IAutomationConditionValidator conditionValidator,
    ICommandAutomationRepository commandAutomationRepository,
    IAutomationAccessService accessService)
    : ICommandHandler<PatchAutomationCommand>
{
    public async Task<Result> Handle(PatchAutomationCommand request, CancellationToken cancellationToken)
    {
        var automation =
            await commandAutomationRepository.GetAutomationReference(request.AutomationId, cancellationToken);

        if (automation == null)
            return Result.Failure([PatchAutomationErrors.AutomationNotFound]);
        
        // It is assumed that user can not change homeRef of automation
        var homeAccess = await accessService.CanManage(automation.HomesReferenceId, request.UserId, cancellationToken);
        
        if (homeAccess.IsFailure)
            return Result.Failure([PatchAutomationErrors.AccessDenied]);
        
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
                return Result.Failure([PatchAutomationErrors.AccessDenied]);
        }

        if (request.Conditions.Count != 0)
        {
            var isOk = await conditionValidator.Validate(request.Conditions, cancellationToken);
            if (isOk.IsFailure)
                return Result.Failure([PatchAutomationErrors.ConditionConfigurationValidationError]);

            automation.Conditions = request.Conditions;
        }

        if (request.Results.Count != 0)
            automation.Results = request.Results;

        if (request.Name != string.Empty)
            automation.View.Name = request.Name;

        if (request.Description != string.Empty)
            automation.View.Description = request.Description;

        if (request.Icon != string.Empty)
            automation.View.Icon = request.Icon;

        if (request.ConditionConnector != ConditionConnector.Null)
            automation.ConditionsConnector = request.ConditionConnector;

        var isAutomationSaved = await commandAutomationRepository.SaveAutomation(automation, cancellationToken);

        return isAutomationSaved;
    }
    
}