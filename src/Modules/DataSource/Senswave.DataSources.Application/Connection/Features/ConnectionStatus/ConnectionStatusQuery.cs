using Senswave.Abstractions.Queries;

namespace Senswave.DataSources.Application.Connection.Features.ConnectionStatus;

public class ConnectionStatusQuery : IQuery<ConnectionStatusModel>
{
    public Guid BrokerId { get; set; }
    public Guid UserId { get; set; }
}
