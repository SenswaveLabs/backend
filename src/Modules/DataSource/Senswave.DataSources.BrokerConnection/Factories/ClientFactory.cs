using Microsoft.Extensions.Logging;
using MQTTnet;
using MQTTnet.Client;
using Senswave.Abstractions.Messaging;
using Senswave.Abstractions.Resulting;
using Senswave.DataSources.BrokerConnection.Clients;
using Senswave.DataSources.BrokerConnection.Clients.Implementations;
using Senswave.DataSources.BrokerConnection.Features.Start;
using Senswave.DataSources.Domain.Brokers.Enums;
using Senswave.DataSources.Domain.Brokers.Extensions;
using Senswave.Shared.Resulting;

namespace Senswave.DataSources.BrokerConnection.Factories;

public class ClientFactory(
    IMessageBus messageBus, 
    ILogger<ClientFactory> logger,
    ILogger<BaseClient> baseClientLogger,
    MqttFactory factory)
{
    #region Errors

    private static readonly Error FailedToCreateClient = Error.Failure("FailedToCreateClient");
    private static readonly Error ClientHasInvalidConfigration = Error.Failure("ClientHasInvalidConfigration");

    #endregion

    public IResult<IClient> Create(StartClientModel data)
    {
        if (!data.ProtocolVersion.IsValidForNetClient())
        {
            logger.LogError("[BrokerId: {brokerid}][SessionId: {sessionId}] Client has invaid protocol version.", data.BrokerId, data.SessionId);
            return Result<IClient>.Failure([ClientHasInvalidConfigration]);
        }

        var mqttOptionsBuilder = new MqttClientOptionsBuilder();

        mqttOptionsBuilder.WithCleanSession(true)
            .WithClientId(data.ClientName)
            .WithTcpServer(data.Server, data.Port)
            .WithKeepAlivePeriod(TimeSpan.FromSeconds(120));

        //TODO: Paramterize
        if (data.Server != "127.0.0.1" && data.Server != "localhost")
            mqttOptionsBuilder.WithTls();

        if (data.ProtocolVersion == BrokerProtocolVersion.MqttV5)
        {
            mqttOptionsBuilder.WithProtocolVersion(MQTTnet.Formatter.MqttProtocolVersion.V500)
                .WithMaximumPacketSize(4 * 1024)
                .WithCleanStart();

            var client = new MqttV5Client(data.BrokerId, data.SessionId, factory, mqttOptionsBuilder, messageBus, baseClientLogger, data.Subscribtions);

            return Result<IClient>.Success(client);
        }
        
        if (data.ProtocolVersion == BrokerProtocolVersion.MqttV310 || data.ProtocolVersion == BrokerProtocolVersion.MqttV311)
        {
            mqttOptionsBuilder.WithCleanSession();

            var client = new MqttV3Client(data.BrokerId, data.SessionId, factory, mqttOptionsBuilder, messageBus, baseClientLogger, data.Subscribtions);

            return Result<IClient>.Success(client);
        }

        logger.LogError("[BrokerId: {brokerid}][SessionId: {sessionId}] Failed to create client.", data.BrokerId, data.SessionId);

        return Result<IClient>.Failure([FailedToCreateClient]);
    }
}
