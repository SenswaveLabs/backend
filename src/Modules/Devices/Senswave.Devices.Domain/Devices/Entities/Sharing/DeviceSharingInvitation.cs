using System.ComponentModel.DataAnnotations;

namespace Senswave.Devices.Domain.Devices.Entities.Sharing;

public class DeviceSharingInvitation: AuditableEntity
{
    [Required]
    public Guid DeviceId { get; set; }
    
    [Required]
    public Guid FriendId { get; set; }
    
    [Required]
    public string Password { get; set; } // TODO: Make this encrypted
    
    public DeviceSharingType Type { get; set; }
}