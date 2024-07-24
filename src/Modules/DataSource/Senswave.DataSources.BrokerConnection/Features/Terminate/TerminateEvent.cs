using Senswave.Abstractions.Events;
using Senswave.DataSources.BrokerConnection.Clients;

namespace Senswave.DataSources.BrokerConnection.Features.FinishClient;

public class TerminateEvent : IModuleEvent
{
    public IClient Client { get; set; }
}
