namespace Senswave.Homes.Application.Rooms.Features.UpdateRoom;

public class UpdateRoomCommand : ICommand
{
    public Guid HomeId { get; set; } = Guid.Empty;
    public Guid RoomId { get; set; } = Guid.Empty;
    public Guid UserId { get; set; } = Guid.Empty;
    private string _name = string.Empty;
    public string Name
    {
        get => _name;
        set => _name = value?.Trim() ?? string.Empty;
    }
}
