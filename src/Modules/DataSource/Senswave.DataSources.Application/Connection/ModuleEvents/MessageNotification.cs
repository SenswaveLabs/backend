using Senswave.Abstractions.Events;

namespace Senswave.DataSources.Application.Connection.ModuleEvents;

public record MessageNotification(Guid BrokerId, Guid SubscribtionId, string Payload) : IModuleEvent;