using Senswave.Abstractions.Commands;

namespace Senswave.Devices.Application.ShareDevices.Features.PostDeviceSharings;

public class PostDeviceSharingsCommand : ICommand
{
    public Guid UserId { get; set; } = Guid.Empty;

    public string FriendEmail { get; set; } = string.Empty;

    public IList<DeviceSharingItemCommand> DeviceSharings = [];
}