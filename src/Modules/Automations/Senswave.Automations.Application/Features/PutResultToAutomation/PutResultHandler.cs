using Senswave.Automations.Domain.Options;
using Senswave.Automations.Domain.Repositories;
using Senswave.Automations.Domain.Services;

namespace Senswave.Automations.Application.Features.PutResultToAutomation;

public class PutResultHandler(
    IOptions<AutomationOptions> options,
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
            return Result.Failure(AutomationAccessErrors.AutomationNotFound);

        var canManage = await automationAccessService.CanManageHome(automation.HomesReference, request.UserId, cancellationToken);

        if (canManage.IsFailure)
            return Result.Failure(canManage.Errors);

        if (automation.Results.Count >= options.Value.Limits.ResultsPerAutomation)
            return Result.Failure(PutResultErrors.ResultsLimitReached);

        if (request.Result!.OperationId is { } operationId)
        {
            var canActOperation = await automationAccessService.CanActDevices(
                automation.HomesReference.HomeId, [operationId], request.UserId, cancellationToken);

            if (!canActOperation)
                return Result.Failure(canActOperation.Errors);
        }

        var prepared = await resultService.Prepare([request.Result], cancellationToken);

        if (prepared.IsFailure)
            return Result.Failure(prepared.Errors);

        var automationResult = prepared.Data.Single();
        automationResult.Automation = automation;

        var response = await commandResultRepository.AddResult(automationResult, cancellationToken);
        if (response.IsFailure)
            return Result.Failure(PutResultErrors.DatabaseError);

        return Result.Success();
    }
}
