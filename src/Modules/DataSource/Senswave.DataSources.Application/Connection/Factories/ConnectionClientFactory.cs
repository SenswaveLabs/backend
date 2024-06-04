using MediatR;
using MQTTnet;
using MQTTnet.Extensions.ManagedClient;
using Senswave.DataSources.Application.Connection.Clients;
using Senswave.DataSources.Domain.Connection.Clients;

namespace Senswave.DataSources.Application.Connection.Factories;

public class ConnectionClientFactory(MqttFactory factory,
    IMediator mediator,
    ILogger<ConnectionClient> logger)
{

    public IConnectionClient CreateBrokerConnection(Guid id)
    {
        var client = factory.CreateManagedMqttClient();
        return new ConnectionClient(id, mediator, client, logger);
    }
}
