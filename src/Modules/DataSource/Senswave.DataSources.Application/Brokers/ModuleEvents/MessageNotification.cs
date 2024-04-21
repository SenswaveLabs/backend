using Senswave.Abstractions.Events;

namespace Senswave.DataSources.Application.Brokers.Events;

public record MessageNotification(Guid BrokerId, Guid SubscribtionId, string Payload) : IModuleEvent; 