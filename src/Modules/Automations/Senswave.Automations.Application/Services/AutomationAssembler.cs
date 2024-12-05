using MassTransit;
using Senswave.Automations.Domain.Entities;
using Senswave.Automations.Domain.Services;
using Senswave.Automations.Domain.ValueObjects;
using Senswave.Integration.Devices.OperationAssemble;

namespace Senswave.Automations.Application.Services;

public class AutomationAssembler(
    IRequestClient<OperationAssembleRequest> operationAssembler) : IAutomationAssembler
{

    public async Task AssembleResults(Automation automation)
    {
        var operationChangedSuccessfully = new List<AutomationResult>();
        
        foreach (var result in automation.Results)
        {
            if (await AssembleResult(result.OperationId, result.ValueToSend))
                operationChangedSuccessfully.Add(result);
        }
    }


    private async Task<bool> AssembleResult(Guid operationId, string valueToSend)
    {
        var response = await operationAssembler
            .GetResponse<OperationAssembleResponse>(Request(operationId, valueToSend));

        return response.Message.IsSuccess;
    }


    private OperationAssembleRequest Request(Guid operationId, string valueToSend) => new()
    {
        OperationId = operationId,
        Value = valueToSend
    };
}