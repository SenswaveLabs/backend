using Senswave.Automations.Domain.Extensions;
using Senswave.Automations.Domain.Entities;
using Senswave.Automations.Domain.Options;
using Senswave.Automations.Domain.Repositories;
using Senswave.Automations.Domain.Services;
using Senswave.Integration.Homes.Home;

namespace Senswave.Automations.Application.Features.CreateAutomation;

public class CreateAutomationHandler(
    IOptions<AutomationOptions> options,
    IAutomationAccessService automationAccessService,
    IAutomationTriggerService triggerService,
    IAutomationConditionService conditionService,
    IAutomationResultService resultService,
    IQueryAutomationRepository queryRepository,
    ICommandAutomationRepository commandRepository,
    IRequestClient<HomeRequest> homeRequestClient,
    ILogger<CreateAutomationHandler> logger) : ICommandHandler<CreateAutomationCommand, Automation>
{
    public async Task<Result<Automation>> Handle(CreateAutomationCommand request, CancellationToken cancellationToken)
    {
        var homeOwnerResult = await GetHomeOwner(request.HomeId);
        if (homeOwnerResult.IsFailure)
        {
            logger.LogWarning("[HomeId: {HomeId}] Failed to get home owner.", request.HomeId);
            return Result<Automation>.Failure(CreateAutomationErrors.FailedToGetHomeOwner);
        }

        var access = await CheckPrivilege(request, homeOwnerResult.Data, cancellationToken);

        if (access.IsFailure)
            return Result<Automation>.Failure(access.Errors);

        var triggers = await triggerService.Prepare([.. request.Triggers], cancellationToken);
        if (triggers.IsFailure)
            return Result<Automation>.Failure(triggers.Errors);

        var conditions = await conditionService.Prepare([.. request.Conditions], cancellationToken);
        if (conditions.IsFailure)
            return Result<Automation>.Failure(conditions.Errors);

        var results = await resultService.Prepare([.. request.Results], cancellationToken);
        if (results.IsFailure)
            return Result<Automation>.Failure(results.Errors);

        var automationWithTheSameName = await queryRepository
            .GetAutomationByName(request.HomeId, request.Name, cancellationToken);

        if (automationWithTheSameName != null)
            return Result<Automation>.Failure(CreateAutomationErrors.NameAlreadyExists);

        // TODO: Redis Lock
        // TODO: Verify nodes using graphs

        var automationsCount = await queryRepository.CountAutomationsByHome(request.HomeId, cancellationToken);

        if (options.Value.Limits.AutomationsPerHome <= automationsCount)
        {
            logger.LogWarning("[HomeId: {HomeId}] Automations limit reached.", request.HomeId);
            return Result<Automation>.Failure(CreateAutomationErrors.AutomationsLimitReached);
        }

        var automation = new Automation
        {
            HomesReference = await GetHomeReference(request.HomeId, homeOwnerResult.Data, cancellationToken),

            Name = request.Name,
            Icon = request.Icon,
            IsEnabled = request.IsEnabled,

            Triggers = triggers.Data,
            Conditions = conditions.Data,
            Results = results.Data,
        };

        var result = await commandRepository.CreateAutomation(automation, cancellationToken);

        if (result.IsFailure)
            return Result<Automation>.Failure(CreateAutomationErrors.FailedToCreate);

        logger.LogInformation("[AutomationId: {AutomationId}] Automation created.", automation.Id);

        return Result<Automation>.Success(automation);
    }

    private async Task<Result> CheckPrivilege(CreateAutomationCommand request, Guid ownerId, CancellationToken cancellationToken)
    {
        var homeReference = new HomeReference { HomeId = request.HomeId, OwnerId = ownerId };
        var homeAccess = await automationAccessService.CanManageHome(
            homeReference, request.UserId, CreateAutomationErrors.FailedToGetHomeOwner, cancellationToken);

        if (homeAccess.IsFailure)
            return homeAccess;

        var conditionOperationIds = request.Conditions
            .Select(x => x.OperationId)
            .ToList();

        var resultOperationIds = request.Results
            .Where(x => x.OperationId.HasValue)
            .Select(x => x.OperationId!.Value)
            .ToList();

        var allOperations = request.Triggers.OperationIds()
            .Union(conditionOperationIds)
            .Union(resultOperationIds)
            .ToList();

        return await automationAccessService.CanActDevices(request.HomeId, allOperations, request.UserId, cancellationToken);
    }

    private async Task<HomeReference> GetHomeReference(Guid homeId, Guid ownerId, CancellationToken cancellationToken)
    {
        var homeReference = await commandRepository.GetHomeReference(homeId, ownerId, cancellationToken);
        if (homeReference is null)
        {
            homeReference = new HomeReference { HomeId = homeId, OwnerId = ownerId };

            var isSavedToDb = await commandRepository.CreateHomeReference(homeReference, cancellationToken);
            if (isSavedToDb.IsSuccess)
                logger.LogDebug("[HomeId: {HomeId}] [OwnerId: {OwnerId}] Home reference created.", homeId, ownerId);
            else
                logger.LogError("[HomeId: {HomeId}] [OwnerId: {OwnerId}] Failed to create home reference.", homeId, ownerId);
        }
        return homeReference;
    }

    private async Task<Result<Guid>> GetHomeOwner(Guid homeId)
    {
        // TODO: Consider creating special service for this
        var response = await homeRequestClient
            .GetResponse<HomeResponse>(new HomeRequest { HomeId = homeId });
        if (response.Message.IsFailure)
        {
            logger.LogWarning("[HomeId: {HomeId}] Failed to get home owner from the homes module.", homeId);
            return Result<Guid>.Failure(CreateAutomationErrors.FailedToGetHomeOwner);
        }

        return Result<Guid>.Success(response.Message.OwnerId);
    }
}
