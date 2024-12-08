using Senswave.Abstractions.Handlers;
using Senswave.Abstractions.Resulting;
using Senswave.Automations.Domain.Repositories;
using Senswave.Automations.Domain.Services;

namespace Senswave.Automations.Application.Features.DeleteAutomation;

public class DeleteAutomationHandler(
    IAutomationAccessService automationAccessService,
    ICommandAutomationRepository commandAutomationRepository)
    : ICommandHandler<DeleteAutomationCommand>
{
    public async Task<Result> Handle(DeleteAutomationCommand request, CancellationToken cancellationToken)
    {
        // Only owner of the home can delete automation
        var automation = await commandAutomationRepository.GetAutomationReference(request.AutomationId, cancellationToken);
        
        if (automation == null)
            return Result.Failure([DeleteAutomationErrors.AutomationNotFound]);

        var isOwner =
            await automationAccessService.IsOwner(automation.HomesReferenceId, request.UserId, cancellationToken);

        if (isOwner.IsFailure)
            return Result.Failure([DeleteAutomationErrors.UserHasNoAccess]);

        var automationDeleted = await commandAutomationRepository.DeleteAutomation(automation, cancellationToken);

        if (automationDeleted.IsFailure)
            return Result.Failure([DeleteAutomationErrors.CanNotDeleteAutomation]);

        return Result.Success();
    }
}