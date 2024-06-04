using Senswave.DataSources.Domain.Connection.Enums;

namespace Senswave.DataSources.Application.Connection.Features.ConnectionStatus;

public class ConnectionStatusModel
{
    public ClientConnectionStatus ConnectionStatus { get; set; }
    public string? ErrorMessage { get; set; }
}
