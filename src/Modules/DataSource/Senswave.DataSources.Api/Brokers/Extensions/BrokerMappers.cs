using Senswave.DataSources.Api.Brokers.Features.GetBroker;
using Senswave.DataSources.Api.Brokers.Features.GetBrokers;
using Senswave.DataSources.Api.Brokers.Features.PostBroker;
using Senswave.DataSources.Application.Brokers.Features.PostBroker;
using Senswave.DataSources.Domain.Brokers.Entities;

namespace Senswave.DataSources.Api.Brokers.Extensions;

public static class BrokerMappers
{
    public static BrokerListItemDto ToListItemDto(this Broker connection)
    {
        return new BrokerListItemDto
        {
            Id = connection.Id,
            Name = connection.Name,
            Description = connection.Description,
            CreatedAt = connection.CreatedAtUtc,
            UpdatedAt = connection.UpdatedAtUtc
        };
    }

    public static BrokerDto ToDto(this Broker connection)
    {
        return new BrokerDto
        {
            Id = connection.Id,
            Name = connection.Name,
            Description = connection.Description,
            Url = connection.BrokerInfo.Url,
            ClientName = connection.BrokerInfo.ClientName,
            Port = connection.BrokerInfo.Port,
            Protocol = connection.BrokerInfo.Protocol,
            CreatedAt = connection.CreatedAtUtc,
            UpdatedAt = connection.UpdatedAtUtc
        };
    }

    public static CreateBrokerConnectionCommand ToCommand(this PostBrokerDto request, string userId)
    {
        return new CreateBrokerConnectionCommand
        {
            UserId = userId,
            Name = request.Name,
            Description = request.Description,
            Username = request.Username,
            Password = request.Password,
            Url = request.Url,
            ClientName = request.ClientName,
            Port = request.Port,
            Protocol = request.Protocol
        };
    }
}
