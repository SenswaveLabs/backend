namespace Senswave.DataSources.Application.Brokers.Brokers.Features.DeleteBrokerV2;

public sealed class DeleteBrokerV2Command : ICommand
{
    public Guid BrokerId { get; set; } = Guid.Empty;
    public Guid UserId { get; set; } = Guid.Empty;
}
