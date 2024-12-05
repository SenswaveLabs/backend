using System.ComponentModel.DataAnnotations;
using Senswave.Abstractions.Entities;
using Senswave.Homes.Domain.Homes.Entities;
using Senswave.Homes.Domain.ShareHomes.Enums;

namespace Senswave.Homes.Domain.ShareHomes.Entities;

public class HomeSharing : AuditableEntity
{
    [Required]
    public Guid UserId { get; set; }

    [Required]
    public Guid HomeId { get; set; }

    [Required]
    public Home Home { get; set; }

    [Required]
    public HomeSharingType SharingType { get; set; }
}