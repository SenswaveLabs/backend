using MediatR;
using Microsoft.Extensions.Logging;
using MQTTnet;
using MQTTnet.Extensions.ManagedClient;
using Senswave.DataSources.Application.Brokers.Models;
using Senswave.DataSources.Domain.Brokers.Models;

namespace Senswave.DataSources.Application.Brokers.Factories;

public class BrokerConnectionFactory(MqttFactory factory,
    IMediator mediator,
    ILogger<BrokerConnection> logger)
{
    
    public IBrokerConnection CreateBrokerConnection(Guid id)
    {
        var client = factory.CreateManagedMqttClient();
        return new BrokerConnection(id, mediator, client, logger);
    }
}
