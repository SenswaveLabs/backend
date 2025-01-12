using Microsoft.Extensions.Logging;
using Senswave.Abstractions.Handlers;
using Senswave.Abstractions.Resulting;
using Senswave.Automations.Domain.Repositories;
using Senswave.Automations.Domain.Services;

namespace Senswave.Automations.Application.Features.EnableAutomation;

public class AutomationStateHandler(
    ICommandAutomationRepository commandAutomationRepository,
    IAutomationAccessService accessService,
    ILogger<AutomationStateHandler> logger) : ICommandHandler<AutomationStateCommand>
{
    public async Task<Result> Handle(AutomationStateCommand request, CancellationToken cancellationToken)
    {
        var automation = await commandAutomationRepository.GetAutomation(request.AutomationId, cancellationToken);

        if (automation == null)
            return Result.Failure([AutomationStateErrors.AutomationNotFound]);

        var canEnable = await accessService.CanManageHome(automation.HomesReferenceId, request.UserId, cancellationToken);

        if (canEnable.IsFailure)
            return Result.Failure([AutomationStateErrors.AccessDenied]);

        automation.IsEnabled = request.IsEnabled;

        var updateResult = await commandAutomationRepository.UpdateAutomation(automation, cancellationToken);

        if (updateResult.IsFailure)
            return Result.Failure(AutomationStateErrors.UpdateFailed, updateResult.Errors);

        logger.LogInformation("[Automation: {automationId}] Automation status changed.", automation.Id);

        return Result.Success();
    }
}