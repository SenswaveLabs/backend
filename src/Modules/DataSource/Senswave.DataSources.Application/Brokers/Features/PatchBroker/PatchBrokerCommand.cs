using Senswave.Abstractions.Commands;

namespace Senswave.DataSources.Application.Brokers.Features.PatchBroker;

public class PatchBrokerCommand : ICommand
{
    public string OwnerId { get; set; } = string.Empty;
    public string BrokerId { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    public string Url { get; set; } = string.Empty;
    public string ClientName { get; set; } = string.Empty;
    public int Port { get; set; }
    public string Protocol { get; set; } = string.Empty;
}
