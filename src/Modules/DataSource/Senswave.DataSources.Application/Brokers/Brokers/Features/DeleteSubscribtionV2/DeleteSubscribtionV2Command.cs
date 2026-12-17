namespace Senswave.DataSources.Application.Brokers.Brokers.Features.DeleteSubscribtionV2;

public sealed class DeleteSubscribtionV2Command : ICommand
{
    public Guid SubscriptionId { get; set; } = Guid.Empty;
    public Guid BrokerId { get; set; } = Guid.Empty;
    public Guid UserId { get; set; } = Guid.Empty;
}
