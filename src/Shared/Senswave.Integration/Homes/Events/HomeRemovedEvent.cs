namespace Senswave.Integration.Homes.Events;

public class HomeRemovedEvent
{
    public Guid HomeId { get; set; }
    public Guid BrokerId { get; set;}
}
