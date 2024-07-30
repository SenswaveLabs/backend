using Senswave.Abstractions.Events;
using Senswave.DataSources.BrokerConnection.Clients;

namespace Senswave.DataSources.BrokerConnection.Features.Terminate;

public class TerminateEvent : IModuleEvent
{
    public IClient Client { get; set; }
}
