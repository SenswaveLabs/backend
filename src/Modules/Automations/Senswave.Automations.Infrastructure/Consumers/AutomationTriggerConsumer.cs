using MassTransit;
using Senswave.Automations.Domain.Entities;
using Senswave.Automations.Domain.Repositories;
using Senswave.Automations.Domain.Services;
using Senswave.Integration.DataTransfer.MessageOperationProcessed;

namespace Senswave.Automations.Infrastructure.Consumers;

public class AutomationTriggerConsumer(
    IQueryAutomationRepository automationRepository,
    IAutomationInterpreter interpreter,
    IAutomationAssembler assembler
    ) : IConsumer<MessageOperationProcessedEvent>
{
    public async Task Consume(ConsumeContext<MessageOperationProcessedEvent> context)
    {
        //todo: fix
        // Get only those automations which may be affected that this operation change
        var operationId = context.Message.OperationId;
        var homeId = context.Message.HomeId;

        var automationsToCheck = await 
            automationRepository.GetAutomationsByHomeIdAndCondition(homeId, operationId, context.CancellationToken);
        
        foreach(var automation in automationsToCheck)
        {
            if (automation.IsEnabled)
                await InterpretAutomation(automation);
        }
    }
    
    private async Task InterpretAutomation(Automation automation)
    {
        var isConditionMet = await interpreter.Interpret(automation);

        if (!isConditionMet)
            return;

        await assembler.AssembleResults(automation);
    }
    
}