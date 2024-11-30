using MassTransit;
using Senswave.Abstractions.Messaging.Interfaces;
using Senswave.Automations.Domain.Entities;
using Senswave.Automations.Domain.Services;
using Senswave.Automations.Domain.ValueObjects;
using Senswave.Integration.DataTransfer.MessageOperationProcessed;
using Senswave.Integration.Devices.OperationAssemble;

namespace Senswave.Automations.Application.Services;

public class AutomationAssembler(
    IRequestClient<OperationAssembleRequest> operationAssembler,
    IPublishMessageBus bus)
    : IAutomationAssembler
{

    public async Task AssembleResults(Automation automation)
    {
        var operationChangedSuccessfully = new List<AutomationResult>();
        
        // Try to send messages to device
        foreach (var result in automation.Results)
        {
            if (await AssembleResult(result.OperationId, result.ValueToSend))
                operationChangedSuccessfully.Add(result);
        }

        //This event is triggered by the OperationAssembleConsumer
        // Trigger another events but only for those operations which was delivered
        //foreach (var result in operationChangedSuccessfully)
        //{
        //    await bus.Publish(new MessageOperationProcessedEvent
        //    {
        //        OperationId = result.OperationId,
        //        HomeId = automation.HomesReferenceId,
        //        Value = result.ValueToSend
        //    });
        //}
    }


    private async Task<bool> AssembleResult(Guid operationId, string valueToSend)
    {
        var response =
            await operationAssembler.GetResponse<OperationAssembleResponse>(Request(operationId, valueToSend));

        return response.Message.IsSuccess;
    }


    private OperationAssembleRequest Request(Guid operationId, string valueToSend)
        => new OperationAssembleRequest
        {
            OperationId = operationId,
            Value = valueToSend
        };
}