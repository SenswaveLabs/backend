using MassTransit;
using Senswave.Abstractions.Handlers;
using Senswave.Abstractions.Resulting;
using Senswave.Automations.Application.Features.AutomationDto;
using Senswave.Automations.Domain.Repositories;
using Senswave.Integration.Homes.HomeAccess;
using Senswave.Automations.Domain.Entities;
using Senswave.Automations.Domain.Services;
using Senswave.Automations.Domain.ValueObjects;
using Senswave.Integration.Devices.OperationNameById;

namespace Senswave.Automations.Application.Features.GetAutomations;

public class GetAutomationsHandler(
    IAutomationAccessService automationAccessService,
    IRequestClient<OperationNameByIdRequest> operationNameClient,
    IQueryAutomationRepository queryAutomationRepository)
    : IQueryHandler<GetAutomationsQuery, IList<AutomationDto.AutomationDto>>
{
    public async Task<Result<IList<AutomationDto.AutomationDto>>> Handle(GetAutomationsQuery request, CancellationToken cancellationToken)
    {
        // Check if user has got access to get this automations
        var homeAccess = await automationAccessService.CanDisplayHome(request.HomeId, request.UserId, cancellationToken);

        if (homeAccess.IsFailure)
            return Result<IList<AutomationDto.AutomationDto>>.Failure([GetAutomationsErrors.AutomationsNotFound]);

        var automations = await queryAutomationRepository.GetAutomationByHomeId(request.HomeId, cancellationToken);
        
        var allOperations = new HashSet<Guid>();
        
        foreach (var automation in automations)
        {
            foreach (var condition in automation.Conditions)
            {
                allOperations.Add(condition.OperationId);
            }

            foreach (var result in automation.Results)
            {
                allOperations.Add(result.OperationId);
            }
        }

        var guidToNameResponse = await operationNameClient.GetResponse<OperationNameByIdsResponse>(
            new OperationNameByIdRequest { OperationIds = allOperations }, cancellationToken);
        
        var automationsDto = automations
            .Select(x => AutomationDto.AutomationDto.ToDto(x, guidToNameResponse.Message.IdToName))
            .ToList();
        
        return Result<IList<AutomationDto.AutomationDto>>.Success(automationsDto);
    }
}