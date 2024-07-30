using Senswave.DataSources.Domain.Brokers.Enums;

namespace Senswave.DataSources.Application.Brokers.Features.GetClient;

public class GetClientStateModel
{
    public ConnectionStatus ConnectionStatus { get; set; }
    public string? ErrorMessage { get; set; }
}
