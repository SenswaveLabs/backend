using Senswave.Abstractions.Handlers;
using Senswave.Abstractions.Resulting;
using Senswave.Automations.Domain.Repositories;
using Senswave.Automations.Domain.Services;

namespace Senswave.Automations.Application.Features.EnableAutomation;

public class EnableAutomationHandler(
    ICommandAutomationRepository commandAutomationRepository,
    IAutomationAccessService accessService)
    : ICommandHandler<EnableAutomationCommand>
{
    public async Task<Result> Handle(EnableAutomationCommand request, CancellationToken cancellationToken)
    {
        var automation = await commandAutomationRepository.GetAutomationReference(request.AutomationId, cancellationToken);

        if (automation == null)
            return Result.Failure([EnableAutomationErrors.AutomationNotFound]);

        var canEnable = await accessService.CanManage(automation.HomesReferenceId, request.UserId, cancellationToken);

        if (canEnable.IsFailure)
            return Result.Failure([EnableAutomationErrors.AccessDenied]);

        automation.IsEnabled = request.IsEnabled!.Value;

        var isSaved = await commandAutomationRepository.SaveAutomation(automation, cancellationToken);

        return isSaved;
    }
}