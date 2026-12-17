using Senswave.Automations.Domain.Entities;
using Senswave.Automations.Domain.Extensions;
using Senswave.Automations.Domain.Repositories;
using Senswave.Automations.Domain.Services;
using Senswave.Integration.Devices.OperationNameById;

namespace Senswave.Automations.Application.Features.AutomationState;

public class AutomationStateHandler(
    ICommandAutomationRepository commandAutomationRepository,
    IAutomationAccessService accessService,
    IRequestClient<OperationNameByIdRequest> operationNameClient,
    ILogger<AutomationStateHandler> logger) : ICommandHandler<AutomationStateCommand>
{
    public async Task<Result> Handle(AutomationStateCommand request, CancellationToken cancellationToken)
    {
        var automation = await commandAutomationRepository.GetAutomation(request.AutomationId, cancellationToken);

        if (automation == null)
            return Result.Failure([AutomationStateErrors.AutomationNotFound]);

        var canEnable = await accessService.CanManageHome(automation.HomesReference, request.UserId, cancellationToken);

        if (canEnable.IsFailure)
            return Result.Failure([AutomationStateErrors.AccessDenied]);

        if (request.IsEnabled)
        {
            var hasMissingOperations = await HasMissingOperations(automation, cancellationToken);

            if (hasMissingOperations)
            {
                logger.LogWarning("[Automation: {automationId}] Automation can not be enabled, because it uses missing operations.", automation.Id);
                return Result.Failure([AutomationStateErrors.AutomationHasMissingOperations]);
            }

            automation.ClearReview();
        }

        automation.IsEnabled = request.IsEnabled;

        var updateResult = await commandAutomationRepository.UpdateAutomation(automation, cancellationToken);

        if (updateResult.IsFailure)
            return Result.Failure(AutomationStateErrors.UpdateFailed, updateResult.Errors);

        logger.LogInformation("[Automation: {automationId}] Automation status changed.", automation.Id);

        return Result.Success();
    }

    private async Task<bool> HasMissingOperations(Automation automation, CancellationToken cancellationToken)
    {
        var operationIds = automation.Conditions.Select(c => c.OperationId)
            .Concat(automation.Results.Select(r => r.OperationId))
            .ToHashSet();

        if (operationIds.Count == 0)
            return false;

        var response = await operationNameClient.GetResponse<OperationNameByIdsResponse>(
            new OperationNameByIdRequest { OperationIds = operationIds }, cancellationToken);

        return operationIds.Any(id => !response.Message.IdToName.ContainsKey(id));
    }
}
