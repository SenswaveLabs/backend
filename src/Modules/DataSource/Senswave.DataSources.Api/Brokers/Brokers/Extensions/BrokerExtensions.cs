using Senswave.DataSources.Api.Brokers.Brokers.Features.GetBroker;
using Senswave.DataSources.Api.Brokers.Brokers.Features.GetBrokers;
using Senswave.DataSources.Api.Brokers.Brokers.Features.PatchBroker;
using Senswave.DataSources.Api.Brokers.Brokers.Features.PostBroker;
using Senswave.DataSources.Application.Brokers.Brokers.Features.PatchBroker;
using Senswave.DataSources.Application.Brokers.Brokers.Features.PostBroker;
using Senswave.DataSources.Domain.Brokers.Brokers.Entities;
using Senswave.DataSources.Domain.Brokers.Brokers.Extensions;

namespace Senswave.DataSources.Api.Brokers.Brokers.Extensions;

public static class BrokerExtensions
{
    public static BrokerListItemDto ToListItemDto(this Broker broker) => new()
    {
        Id = broker.Id,
        Name = broker.Name,
        Server = $"{broker.BrokerInfo.Url}:{broker.BrokerInfo.Port}",

        CreatedAt = broker.CreatedAtUtc,
        UpdatedAt = broker.UpdatedAtUtc
    };

    public static BrokerDto ToDto(this Broker broker) => new()
    {
        Id = broker.Id,
        Name = broker.Name,

        Url = broker.BrokerInfo.Url,
        ClientName = broker.BrokerInfo.ClientName,
        Port = broker.BrokerInfo.Port,
        ProtocolVersion = broker.BrokerInfo.ProtocolVersion.FromProtocol(),
        CreatedAt = broker.CreatedAtUtc,
        UpdatedAt = broker.UpdatedAtUtc
    };

    public static PostBrokerCommand ToCommand(this CreateBrokerRequest dto, Guid userId) => new()
    {
        UserId = userId,
        Name = dto.Name,

        Url = dto.Url,
        ClientName = dto.ClientName,
        Port = dto.Port,
        ProtocolVersion = dto.ProtocolVersion.ToProtocol(),
        UseTls = dto.UseTls,

        Password = dto.Password,
        Username = dto.Username
    };

    public static PatchBrokerCommand ToCommand(this PatchBrokerDto dto, Guid userId, Guid brokerId)
    {
        var patchBrokerCommand = new PatchBrokerCommand()
        {
            UserId = userId,
            BrokerId = brokerId,
            Name = dto.Name,

            Url = dto.Url,
            ClientName = dto.ClientName,
            ProtocolVersion = dto.ProtocolVersion.ToProtocol(),

            Password = dto.Password,
            Username = dto.Username
        };

        if (dto.Port.HasValue && dto.Port != 0)
            patchBrokerCommand.Port = dto.Port.Value;

        if (dto.UseTls.HasValue)
            patchBrokerCommand.UseTls = dto.UseTls.Value;

        return patchBrokerCommand;
    }
}
