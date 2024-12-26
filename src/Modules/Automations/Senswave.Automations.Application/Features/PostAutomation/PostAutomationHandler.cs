using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Senswave.Abstractions.Handlers;
using Senswave.Abstractions.Resulting;
using Senswave.Automations.Domain.Entities;
using Senswave.Automations.Domain.Options;
using Senswave.Automations.Domain.Repositories;
using Senswave.Automations.Domain.Services;

namespace Senswave.Automations.Application.Features.PostAutomation;

public class PostAutomationHandler(
    IOptions<AutomationOptions> options,
    IAutomationAccessService automationAccessService,
    IAutomationConditionValidator conditionValidator,
    IQueryAutomationRepository queryRepository,
    ICommandAutomationRepository commandRepository,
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

        var automationWithTheSameName = await queryRepository
            .GetAutomationByName(request.HomeId, request.Name, cancellationToken);

        if (automationWithTheSameName != null)
            return Result<Guid>.Failure(PostAutomationErrors.NameAlreadyExists);

        // TODO: Redis Lock
        // TODO: Verify nodes using graphs

        var automationsCount = await queryRepository.CountAutomationsByHome(request.HomeId, cancellationToken);

        if (options.Value.Limits.AutomationsPerHome <= automationsCount)
        {
            logger.LogWarning("[Home: {homeId}] Automations limit reached.", request.HomeId);
            return Result<Guid>.Failure(PostAutomationErrors.AutomationsLimitReached);
        }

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

        var result = await commandRepository.CreateAutomation(automation, cancellationToken);

        if (result.IsFailure)
            return Result<Guid>.Failure(PostAutomationErrors.FailedToCreate);

        logger.LogInformation("[Automation: {automationId}] Automation created.", automation.Id);

        return Result<Guid>.Success(automation.Id);
    }
    
    private async Task<bool> CheckPrivilege(PostAutomationCommand request, CancellationToken cancellationToken)
    {
        var homeAccess = await automationAccessService.CanManageHome(request.HomeId, request.UserId, cancellationToken);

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