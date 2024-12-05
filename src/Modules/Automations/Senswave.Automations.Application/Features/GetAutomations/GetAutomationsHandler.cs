using MassTransit;
using Senswave.Abstractions.Handlers;
using Senswave.Abstractions.Resulting;
using Senswave.Automations.Domain.Repositories;
using Senswave.Integration.Homes.HomeAccess;
using Senswave.Automations.Application.Features.GetAutomations.AutomationDto;
using Senswave.Automations.Domain.Entities;
using Senswave.Automations.Domain.ValueObjects;
using Senswave.Integration.Devices.OperationNameById;

namespace Senswave.Automations.Application.Features.GetAutomations;

public class GetAutomationsHandler(
    IRequestClient<HomeAccessRequest> homeAccessClient,
    IRequestClient<OperationNameByIdRequest> operationNameClient,
    IQueryAutomationRepository queryAutomationRepository)
    : IQueryHandler<GetAutomationsQuery, IList<AutomationDto.AutomationDto>>
{
    private static readonly string RequiredHomeAccess = "Display";
    
    public async Task<Result<IList<AutomationDto.AutomationDto>>> Handle(GetAutomationsQuery request, CancellationToken cancellationToken)
    {
        // Check if user has got access to get this automations
        var homeAccess = await homeAccessClient.GetResponse<HomeAccessResponse>(
            new HomeAccessRequest
            {
                HomeId = request.HomeId,
                UserId = request.UserId,
                SharingType = RequiredHomeAccess
            }, cancellationToken);

        if (homeAccess.Message.IsFailure)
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
            .Select(x => ToDto(x, guidToNameResponse.Message.IdToName))
            .ToList();
        
        return Result<IList<AutomationDto.AutomationDto>>.Success(automationsDto);
    }

    private AutomationDto.AutomationDto ToDto(Automation automation, IDictionary<Guid, string> operationIdToOperationName)
        => new AutomationDto.AutomationDto
        {
            Id = automation.Id,
            HomeId = automation.HomesReferenceId,
            Name = automation.View.Name,
            Description = automation.View.Description,
            Icon = automation.View.Icon,

            ConditionConnector = automation.ConditionsConnector.ToString(),
            
            Conditions = automation.Conditions
                .Select(x => ToDto(x, operationIdToOperationName))
                .ToList(),
            Results = automation.Results
                .Select(x => ToDto(x, operationIdToOperationName))
                .ToList()
        };

    private ConditionDto ToDto(AutomationCondition condition, IDictionary<Guid, string> operationIdToOperationName)
        => new ConditionDto
        {
            OperationId = condition.OperationId,
            OperationName = operationIdToOperationName[condition.OperationId],
            ConditionType = condition.ConditionType.ToString(),
            ConditionConfiguration = condition.ConditionConfiguration.RootElement.ToString()
        };

    private ResultDto ToDto(AutomationResult result, IDictionary<Guid, string> operationIdToOperationName)
        => new ResultDto
        {
            OperationId = result.OperationId,
            OperationName = operationIdToOperationName[result.OperationId],
            ValueToSend = result.ValueToSend
        };


}