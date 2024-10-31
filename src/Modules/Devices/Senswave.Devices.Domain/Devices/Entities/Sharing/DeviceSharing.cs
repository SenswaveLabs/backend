using System.ComponentModel.DataAnnotations;

namespace Senswave.Devices.Domain.Devices.Entities.Sharing;

public class DeviceSharing : AuditableEntity
{
    [Required]
    public Guid UserId { get; set; }
    
    [Required]
    public Device Device { get; set; }
    
    [Required]
    public DeviceSharingType SharingType { get; set; }
}