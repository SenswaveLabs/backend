using System.ComponentModel.DataAnnotations;
using Senswave.Devices.Domain.Devices.Entities;

namespace Senswave.Devices.Domain.ShareDevices.Entites;

public class DeviceSharing : AuditableEntity
{
    [Required]
    public Guid UserId { get; set; }

    [Required]
    public Device Device { get; set; }

    [Required]
    public DeviceSharingType SharingType { get; set; }
}