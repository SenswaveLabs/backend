using Senswave.DataSources.Api.Contracts;
using Senswave.DataSources.Application.Brokers.Commands;
using Senswave.DataSources.Domain.Brokers.Entities;

namespace Senswave.DataSources.Api.Extensions;

public static class BrokerConnectionMappers
{
    public static BrokerConnectionListItemDto ToListItemDto(this Broker connection)
    {
        return new BrokerConnectionListItemDto
        {
            Id = connection.Id,
            Name = connection.Name,
            Description = connection.Description,
            CreatedAt = connection.CreatedAtUtc,
            UpdatedAt = connection.UpdatedAtUtc
        };
    }

    public static CreateBrokerConnectionCommand ToCommand(this PostBrokerConnectionDto request, string userId)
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
