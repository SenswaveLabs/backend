using Senswave.Abstractions.Entities;
using Senswave.DataFlow.Domain.ValueObjects;

namespace Senswave.DataFlow.Domain.Entities;

public class Subscribtion : Entity
{
    public Guid ControlId { get; set; }
    public Guid BrokerId { get; set; }
    public IList<SubscribtionEvent> Events { get; set; } = new List<SubscribtionEvent>();
}
