using Senswave.DataSources.Application.Contracts;
using Senswave.DataSources.Domain.BrokerConnections.Commands;
using Senswave.DataSources.Domain.BrokerConnections.Entities;

namespace Senswave.DataSources.Application.Extensions;

public static class BrokerConnectionMappers
{
    public static BrokerConnectionListItemDto ToListItemDto(this BrokerConnection connection)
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
