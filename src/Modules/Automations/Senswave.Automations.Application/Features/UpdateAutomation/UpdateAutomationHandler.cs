using Senswave.Automations.Domain.Repositories;
using Senswave.Automations.Domain.Services;

namespace Senswave.Automations.Application.Features.UpdateAutomation;

public class UpdateAutomationHandler(
    ICommandAutomationRepository commandAutomationRepository,
    IAutomationAccessService accessService,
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

        if (request.Name != string.Empty)
            automation.Name = request.Name;

        if (request.Icon != string.Empty)
            automation.Icon = request.Icon;

        var updateResult = await commandAutomationRepository.UpdateAutomation(automation, cancellationToken);

        if (updateResult.IsFailure)
            return Result.Failure(UpdateAutomationErrors.AutomationUpdateFailed);

        logger.LogInformation("[Automation: {automationId}] Automation updated.", automation.Id);

        return Result.Success();
    }
}
