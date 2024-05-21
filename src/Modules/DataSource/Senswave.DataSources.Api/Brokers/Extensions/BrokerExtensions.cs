using Senswave.DataSources.Api.Brokers.Features.GetBroker;
using Senswave.DataSources.Api.Brokers.Features.GetBrokers;
using Senswave.DataSources.Api.Brokers.Features.PatchBroker;
using Senswave.DataSources.Api.Brokers.Features.PostBroker;
using Senswave.DataSources.Application.Brokers.Features.PatchBroker;
using Senswave.DataSources.Application.Brokers.Features.PostBroker;
using Senswave.DataSources.Domain.Brokers.Entities;

namespace Senswave.DataSources.Api.Brokers.Extensions;

public static class BrokerExtensions
{
    public static BrokerListItemDto ToListItemDto(this Broker connection) => new()
    {
        Id = connection.Id,
        Name = connection.Name,
        Description = connection.Description,
        CreatedAt = connection.CreatedAtUtc,
        UpdatedAt = connection.UpdatedAtUtc
    };

    public static BrokerDto ToDto(this Broker connection) => new()
    {
        Id = connection.Id,
        Name = connection.Name,
        Description = connection.Description,
        Url = connection.BrokerInfo.Url,
        ClientName = connection.BrokerInfo.ClientName,
        Port = connection.BrokerInfo.Port,
        ProtocolVersion = connection.BrokerInfo.ProtocolVersion.FromBrokerProtocolVersion(),
        CreatedAt = connection.CreatedAtUtc,
        UpdatedAt = connection.UpdatedAtUtc
    };

    public static PostBrokerCommand ToCommand(this PostBrokerDto request, Guid userId)
    {
        var version = request.ProtocolVersion.ToBrokerProtocolVersion();

        return new()
        {
            UserId = userId,
            Name = request.Name,
            Description = request.Description,
            Username = request.Username,
            Password = request.Password,
            Url = request.Url,
            ClientName = request.ClientName,
            Port = request.Port,
            ProtocolVersion = version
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
        ProtocolVersion = dto.ProtocolVersion.ToBrokerProtocolVersion()
    };

}
