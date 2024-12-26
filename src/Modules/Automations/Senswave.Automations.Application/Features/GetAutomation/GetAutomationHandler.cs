using MassTransit;
using Senswave.Abstractions.Handlers;
using Senswave.Abstractions.Queries;
using Senswave.Abstractions.Resulting;
using Senswave.Automations.Domain.Repositories;
using Senswave.Automations.Domain.Services;
using Senswave.Integration.Devices.OperationNameById;

namespace Senswave.Automations.Application.Features.GetAutomation;

public class GetAutomationHandler(
    IQueryAutomationRepository queryAutomationRepository,
    IAutomationAccessService accessService,
    IRequestClient<OperationNameByIdRequest> operationNameClient)
    : IQueryHandler<GetAutomationQuery, AutomationDto.AutomationDto>
{
    public async Task<Result<AutomationDto.AutomationDto>> Handle(GetAutomationQuery request, CancellationToken cancellationToken)
    {
        var automation = await queryAutomationRepository.GetAutomation(request.AutomationId, cancellationToken);

        if (automation == null)
            return Result<AutomationDto.AutomationDto>.Failure([GetAutomationErrors.AutomationNotFound]);

        var canDisplay = await accessService.CanDisplayHome(automation.HomesReferenceId, request.UserId, cancellationToken);

        if (canDisplay.IsFailure)
            return Result<AutomationDto.AutomationDto>.Failure([GetAutomationErrors.AccessDenied]);

        var allOperations = new HashSet<Guid>(
            automation.Conditions.Select(c => c.OperationId)
                .Concat(automation.Results.Select(r => r.OperationId)));
        
        var guidToNameResponse = await operationNameClient.GetResponse<OperationNameByIdsResponse>(
            new OperationNameByIdRequest { OperationIds = allOperations }, cancellationToken);

        var automationDto = AutomationDto.AutomationDto.ToDto(automation, guidToNameResponse.Message.IdToName);

        return Result<AutomationDto.AutomationDto>.Success(automationDto);
    }
}