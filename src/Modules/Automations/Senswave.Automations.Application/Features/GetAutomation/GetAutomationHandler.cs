using Senswave.Automations.Domain.Extensions;
using Senswave.Automations.Domain.Options;
using Senswave.Automations.Domain.Repositories;
using Senswave.Automations.Domain.Services;
using Senswave.Integration.Devices.OperationNameById;

namespace Senswave.Automations.Application.Features.GetAutomation;

public class GetAutomationHandler(
    IQueryAutomationRepository queryAutomationRepository,
    IAutomationAccessService accessService,
    IOptions<AutomationOptions> options,
    TimeProvider timeProvider,
    IRequestClient<OperationNameByIdRequest> operationNameClient)
    : IQueryHandler<GetAutomationQuery, Models.AutomationModel>
{
    public async Task<Result<Models.AutomationModel>> Handle(GetAutomationQuery request, CancellationToken cancellationToken)
    {
        var automation = await queryAutomationRepository.GetAutomation(request.AutomationId, cancellationToken);

        if (automation is null)
            return Result<Models.AutomationModel>.Failure([GetAutomationErrors.AutomationNotFound]);

        var canDisplay = await accessService.CanDisplayHome(automation.HomesReference, request.UserId, cancellationToken);

        if (canDisplay.IsFailure)
            return Result<Models.AutomationModel>.Failure([GetAutomationErrors.AccessDenied]);

        var allOperations = new HashSet<Guid>(
            automation.Conditions.Select(c => c.OperationId)
                .Concat(automation.Triggers.OperationIds())
                .Concat(automation.Results
                    .Where(r => r.OperationId.HasValue)
                    .Select(r => r.OperationId!.Value)));

        var guidToNameResponse = await operationNameClient.GetResponse<OperationNameByIdsResponse>(
            new OperationNameByIdRequest { OperationIds = allOperations }, cancellationToken);

        var automationDto = Models.AutomationModel.ToDto(
            automation, guidToNameResponse.Message.IdToName, options.Value.Limits, timeProvider.GetUtcNow().UtcDateTime);

        return Result<Models.AutomationModel>.Success(automationDto);
    }
}
