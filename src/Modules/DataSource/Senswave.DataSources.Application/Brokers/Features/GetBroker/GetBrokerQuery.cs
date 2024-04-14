using Senswave.Abstractions.Queries;
using Senswave.DataSources.Domain.Brokers.Entities;

namespace Senswave.DataSources.Application.Brokers.Features.GetBroker;

public class GetBrokerQuery : IQuery<Broker>
{
    public string OwnerId { get; set; }

    public string BrokerId { get; set; }
}
