using MassTransit;
using Senswave.Abstractions.Handlers;
using Senswave.Abstractions.Queries;
using Senswave.Abstractions.Resulting;
using Senswave.Automations.Domain.Repositories;
using Senswave.Automations.Domain.Services;
using Senswave.Integration.Devices.OperationNameById;

namespace Senswave.Automations.Application.Features.DisplayAutomation;

public class DisplayAutomationHandler(
    IQueryAutomationRepository queryAutomationRepository,
    IAutomationAccessService accessService,
    IRequestClient<OperationNameByIdRequest> operationNameClient)
    : IQueryHandler<DisplayAutomationQuery, Models.AutomationModel>
{
    public async Task<Result<Models.AutomationModel>> Handle(DisplayAutomationQuery request, CancellationToken cancellationToken)
    {
        var automation = await queryAutomationRepository.GetAutomation(request.AutomationId, cancellationToken);

        if (automation == null)
            return Result<Models.AutomationModel>.Failure([DisplayAutomationErrors.AutomationNotFound]);

        var canDisplay = await accessService.CanDisplayHome(automation.HomesReferenceId, request.UserId, cancellationToken);

        if (canDisplay.IsFailure)
            return Result<Models.AutomationModel>.Failure([DisplayAutomationErrors.AccessDenied]);

        var allOperations = new HashSet<Guid>(
            automation.Conditions.Select(c => c.OperationId)
                .Concat(automation.Results.Select(r => r.OperationId)));

        var guidToNameResponse = await operationNameClient.GetResponse<OperationNameByIdsResponse>(
            new OperationNameByIdRequest { OperationIds = allOperations }, cancellationToken);

        var automationDto = Models.AutomationModel.ToDto(automation, guidToNameResponse.Message.IdToName);

        return Result<Models.AutomationModel>.Success(automationDto);
    }
}