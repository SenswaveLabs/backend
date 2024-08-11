using Senswave.Abstractions.Queries;

namespace Senswave.DataSources.Application.Brokers.Clients.GetClientState;

public class ClientStateQuery : IQuery<ClientStateModel>
{
    public Guid BrokerId { get; set; }
    public Guid UserId { get; set; }
}
