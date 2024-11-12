using System.ComponentModel.DataAnnotations;
using Senswave.Abstractions.Entities;
using Senswave.Homes.Domain.ShareHomes.Enums;

namespace Senswave.Homes.Domain.ShareHomes.Entities;

public class HomeSharingInvitation : AuditableEntity
{
    [Required]
    public Guid HomeId { get; set; }

    [Required]
    public Guid FriendId { get; set; }

    [Required]
    public string Password { get; set; } // TODO: Make this encrypted

    public HomeSharingType Type { get; set; }

}