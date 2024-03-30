using Senswave.DataSources.Application.Contracts;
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
            CreatedAt = connection.CreatedAt,
            UpdatedAt = connection.UpdatedAt
        };
    }
}
