using Senswave.DataSources.Api.Brokers.Brokers.Features.GetBroker;
using Senswave.DataSources.Api.Brokers.Brokers.Features.GetBrokers;
using Senswave.DataSources.Api.Brokers.Brokers.Features.PatchBroker;
using Senswave.DataSources.Api.Brokers.Brokers.Features.PostBroker;
using Senswave.DataSources.Application.Brokers.Brokers.PatchBroker;
using Senswave.DataSources.Application.Brokers.Brokers.PostBroker;
using Senswave.DataSources.Domain.Brokers.Brokers.Entities;
using Senswave.DataSources.Domain.Brokers.Brokers.Extensions;

namespace Senswave.DataSources.Api.Brokers.Brokers.Extensions;

public static class BrokerExtensions
{
    public static BrokerListItemDto ToListItemDto(this Broker broker) => new()
    {
        Id = broker.Id,
        Name = broker.Name,
        Description = broker.Description,
        CreatedAt = broker.CreatedAtUtc,
        UpdatedAt = broker.UpdatedAtUtc
    };

    public static BrokerDto ToDto(this Broker broker) => new()
    {
        Id = broker.Id,
        Name = broker.Name,
        Description = broker.Description,
        Url = broker.BrokerInfo.Url,
        ClientName = broker.BrokerInfo.ClientName,
        Port = broker.BrokerInfo.Port,
        ProtocolVersion = broker.BrokerInfo.ProtocolVersion.FromProtocol(),
        CreatedAt = broker.CreatedAtUtc,
        UpdatedAt = broker.UpdatedAtUtc
    };

    public static PostBrokerCommand ToCommand(this PostBrokerDto dto, Guid userId)
    {
        var version = dto.ProtocolVersion.ToProtocol();

        return new()
        {
            UserId = userId,
            Name = dto.Name,
            Description = dto.Description,
            Url = dto.Url,
            ClientName = dto.ClientName,
            Port = dto.Port,
            ProtocolVersion = version,
            UseTls = dto.UseTls
        };
    }

    public static PatchBrokerCommand ToCommand(this PatchBrokerDto dto, Guid userId, Guid brokerId) => new()
    {
        UserId = userId,
        BrokerId = brokerId,
        Name = dto.Name,
        Description = dto.Description,
        Url = dto.Url,
        ClientName = dto.ClientName,
        Port = dto.Port,
        ProtocolVersion = dto.ProtocolVersion.ToProtocol(),
        UseTls = dto.UseTls
    };

}
