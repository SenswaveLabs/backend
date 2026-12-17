using Senswave.Automations.Domain.Entities;

namespace Senswave.Automations.Domain.Services;

public interface IAutomationAssembler
{
    Task AssembleResults(Automation automation);
}
