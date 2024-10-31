using Senswave.Abstractions.Commands;
using Senswave.Devices.Application.Devices.Features.GetDeviceSharings;

namespace Senswave.Devices.Application.Devices.Features.PostDeviceSharings;

public class PostDeviceSharingsCommand : ICommand
{
    public Guid UserId { get; set; } = Guid.Empty;

    public string FriendEmail { get; set; } = string.Empty;

    public IList<DeviceSharingItemCommand> DeviceSharings = [];
}