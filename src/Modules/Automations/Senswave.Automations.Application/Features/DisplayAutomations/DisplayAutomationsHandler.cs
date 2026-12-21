using Senswave.Automations.Domain.Options;
using Senswave.Automations.Domain.Repositories;
using Senswave.Automations.Domain.Services;
using Senswave.Integration.Devices.OperationNameById;

namespace Senswave.Automations.Application.Features.DisplayAutomations;

public class DisplayAutomationsHandler(
    IAutomationAccessService automationAccessService,
    IRequestClient<OperationNameByIdRequest> operationNameClient,
    IQueryAutomationRepository queryAutomationRepository,
    IOptions<AutomationOptions> options,
    TimeProvider timeProvider,
    ILogger<DisplayAutomationsHandler> logger)
    : IQueryHandler<DisplayAutomationsQuery, Models.AutomationListModel>
{
    public async Task<Result<Models.AutomationListModel>> Handle(DisplayAutomationsQuery request, CancellationToken cancellationToken)
    {
        // Check if user has got access to get this automations
        var homeReference = await queryAutomationRepository.GetHomeReference(request.HomeId, cancellationToken);

        if (homeReference is null)
        {
            // The reference exists only while the home has automations, so ask Homes about access.
            var access = await automationAccessService.CanDisplayHome(request.HomeId, request.UserId, cancellationToken);

            if (access.IsFailure)
                return Result<Models.AutomationListModel>.Failure([DisplayAutomationsErrors.AutomationsNotFound]);

            logger.LogInformation("[Home: {homeId}] Home has no automations, returning an empty list.", request.HomeId);
            return Result<Models.AutomationListModel>.Success(new()
            {
                HomeRunLimits = Models.HomeRunLimitsModel.ToDto(null, options.Value.Limits, timeProvider.GetUtcNow().UtcDateTime)
            });
        }

        var homeAccess = await automationAccessService.CanDisplayHome(homeReference, request.UserId, cancellationToken);

        if (homeAccess.IsFailure)
            return Result<Models.AutomationListModel>.Failure([DisplayAutomationsErrors.AutomationsNotFound]);

        var automations = await queryAutomationRepository.GetAutomationByHomeId(request.HomeId, cancellationToken);

        var allOperations = new HashSet<Guid>();

        foreach (var automation in automations)
        {
            foreach (var trigger in automation.Triggers)
            {
                if (trigger.OperationId is { } triggerOperationId)
                    allOperations.Add(triggerOperationId);
            }

            foreach (var condition in automation.Conditions)
            {
                allOperations.Add(condition.OperationId);
            }

            foreach (var result in automation.Results)
            {
                if (result.OperationId is { } id)
                    allOperations.Add(id);
            }
        }

        var guidToNameResponse = await operationNameClient.GetResponse<OperationNameByIdsResponse>(
            new OperationNameByIdRequest { OperationIds = allOperations }, cancellationToken);

        var nowUtc = timeProvider.GetUtcNow().UtcDateTime;

        var automationsDto = automations
            .Select(x => Models.AutomationModel.ToDto(x, guidToNameResponse.Message.IdToName, options.Value.Limits, nowUtc))
            .ToList();

        return Result<Models.AutomationListModel>.Success(new()
        {
            Items = automationsDto,
            HomeRunLimits = Models.HomeRunLimitsModel.ToDto(homeReference, options.Value.Limits, nowUtc)
        });
    }
}
