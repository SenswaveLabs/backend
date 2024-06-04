namespace Senswave.Integration.Homes.Events;

//TODO: Event unused :(
public class HomeBrokerAssignedEvent
{
    //TODO: We are assuming that broker is connected all the time 
    // Event in case when we didn't start automatically the connection
    public Guid HomeId { get; set; }
    public Guid BrokerId { get; set; }
}
