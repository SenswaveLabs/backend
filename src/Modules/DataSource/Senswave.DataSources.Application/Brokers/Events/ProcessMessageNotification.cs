using Senswave.Abstractions.Events;

namespace Senswave.DataSources.Application.Brokers.Events;

public record ProcessMessageNotification(Guid BrokerId, Guid ControlId, string Payload) : IModuleEvent; 