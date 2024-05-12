namespace Senswave.Integration.Homes.RoomAccess;

public class RoomAccessRequest
{
    public Guid HomeId { get; set; }
    public Guid RoomId { get; set; }
    public Guid UserId { get; set; }
}
