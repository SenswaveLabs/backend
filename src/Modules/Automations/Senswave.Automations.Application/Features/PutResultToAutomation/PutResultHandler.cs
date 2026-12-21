using Senswave.Automations.Domain.Repositories;
using Senswave.Automations.Domain.Services;

namespace Senswave.Automations.Application.Features.PutResultToAutomation;

public class PutResultHandler(
    IAutomationAccessService automationAccessService,
    ICommandAutomationRepository commandAutomationRepository,
    ICommandResultRepository commandResultRepository,
    IAutomationResultService resultService)
    : ICommandHandler<PutResultCommand>
{
    public async Task<Result> Handle(PutResultCommand request, CancellationToken cancellationToken)
    {
        // Only owner of the home can modify automation ( like adding results )
        var automation = await commandAutomationRepository.GetAutomation(request.AutomationId, cancellationToken);
        if (automation is null)
            return Result.Failure([PutResultErrors.AutomationNotFound]);

        var canManage = await automationAccessService.CanManageHome(automation.HomesReference, request.UserId, cancellationToken);

        if (canManage.IsFailure)
            return Result.Failure([PutResultErrors.UserHasNoAccess]);

        if (request.Result!.OperationId is { } operationId)
        {
            var canActOperation = await automationAccessService.CanActDevices([operationId], request.UserId, cancellationToken);

            if (!canActOperation)
                return Result.Failure([PutResultErrors.UserHasNoAccess]);
        }

        var prepared = await resultService.Prepare(request.Result, cancellationToken);

        if (prepared.IsFailure)
            return Result.Failure(prepared.Errors);

        var automationResult = prepared.Data;
        automationResult.Automation = automation;

        var response = await commandResultRepository.AddResult(automationResult, cancellationToken);
        if (response.IsFailure)
            return Result.Failure([PutResultErrors.DatabaseError]);

        return Result.Success();
    }
}
