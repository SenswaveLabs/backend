using Microsoft.Extensions.Logging;
using Senswave.Abstractions.Handlers;
using Senswave.Abstractions.Resulting;
using Senswave.Automations.Domain.Entities;
using Senswave.Automations.Domain.Repositories;
using Senswave.Automations.Domain.Services;

namespace Senswave.Automations.Application.Features.PostAutomation;

public class PostAutomationHandler(
    IAutomationAccessService automationAccessService,
    IAutomationConditionValidator conditionValidator,
    IQueryAutomationRepository queryAutomationRepository,
    ICommandAutomationRepository commandAutomationRepository,
    ILogger<PostAutomationHandler> logger) : ICommandHandler<PostAutomationCommand, Guid>
{
    public async Task<Result<Guid>> Handle(PostAutomationCommand request, CancellationToken cancellationToken)
    {
        if (!await CheckPrivilege(request, cancellationToken))
            return Result<Guid>.Failure(PostAutomationErrors.AccessDenied);
        
        var isValidationOk = await conditionValidator
            .Validate(request.Conditions, cancellationToken);

        if (isValidationOk.IsFailure)
            return Result<Guid>.Failure(PostAutomationErrors.ConditionConfigurationValidationError);

        var automationWithTheSameName = await queryAutomationRepository
            .GetAutomationByName(request.HomeId, request.Name, cancellationToken);

        if (automationWithTheSameName != null)
            return Result<Guid>.Failure(PostAutomationErrors.NameAlreadyExists);

        var automation = new Automation
        {
            HomesReferenceId = request.HomeId,

            Name = request.Name,
            Icon = request.Icon,
            IsEnabled = request.IsEnabled,

            Conditions = request.Conditions,
            ConditionsConnector = request.ConditionConnector,
            Results = request.Results,

            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow
        };

        var result = await commandAutomationRepository.CreateAutomation(automation, cancellationToken);

        if (result.IsFailure)
            return Result<Guid>.Failure(PostAutomationErrors.FailedToCreate);

        logger.LogInformation("[Automation: {automationId}] Automation created.", automation.Id);

        return Result<Guid>.Success(automation.Id);
    }
    
    private async Task<bool> CheckPrivilege(PostAutomationCommand request, CancellationToken cancellationToken)
    {
        var homeAccess = await automationAccessService.CanManage(request.HomeId, request.UserId, cancellationToken);

        if (homeAccess.IsFailure)
            return false;

        var conditionOperationIds = request.Conditions
            .Select(x => x.OperationId)
            .ToList();

        var resultOperationIds = request.Results
            .Select(x => x.OperationId)
            .ToList();

        var allOperations = conditionOperationIds
            .Union(resultOperationIds)
            .ToList();

        var operationAccess = await automationAccessService.CanActDevices(allOperations, request.UserId, cancellationToken);

        if (operationAccess.IsFailure)
            return false;

        return true;
    }
}