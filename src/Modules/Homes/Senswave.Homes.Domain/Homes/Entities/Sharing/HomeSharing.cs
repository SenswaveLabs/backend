using System.ComponentModel.DataAnnotations;
using Senswave.Abstractions.Entities;

namespace Senswave.Homes.Domain.Homes.Entities.Sharing;

public class HomeSharing : AuditableEntity
{
    [Required]
    public Guid UserId { get; set; }
    
    [Required]
    public Home Home { get; set; }
    
    [Required]
    public HomeSharingType SharingType { get; set; }
}