using Microsoft.Extensions.Logging;
using Senswave.Abstractions.Handlers;
using Senswave.Abstractions.Resulting;
using Senswave.Automations.Domain.Repositories;
using Senswave.Automations.Domain.Services;

namespace Senswave.Automations.Application.Features.EnableAutomation;

public class EnableAutomationHandler(
    ICommandAutomationRepository commandAutomationRepository,
    IAutomationAccessService accessService,
    ILogger<EnableAutomationHandler> logger) : ICommandHandler<EnableAutomationCommand>
{
    public async Task<Result> Handle(EnableAutomationCommand request, CancellationToken cancellationToken)
    {
        var automation = await commandAutomationRepository.GetAutomation(request.AutomationId, cancellationToken);

        if (automation == null)
            return Result.Failure([EnableAutomationErrors.AutomationNotFound]);

        var canEnable = await accessService.CanManageHome(automation.HomesReferenceId, request.UserId, cancellationToken);

        if (canEnable.IsFailure)
            return Result.Failure([EnableAutomationErrors.AccessDenied]);

        automation.IsEnabled = request.IsEnabled;

        var updateResult = await commandAutomationRepository.UpdateAutomation(automation, cancellationToken);

        if (updateResult.IsFailure)
            return Result.Failure(EnableAutomationErrors.UpdateFailed, updateResult.Errors);

        logger.LogInformation("[Automation: {automationId}] Automation status changed.", automation.Id);

        return Result.Success();
    }
}