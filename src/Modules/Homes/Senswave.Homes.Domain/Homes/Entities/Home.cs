using Senswave.Abstractions.Entities;
using Senswave.Homes.Domain.Homes.ValueObjects;
using Senswave.Homes.Domain.Rooms.Entities;
using Senswave.Homes.Domain.ShareHomes.Entities;
using Senswave.Shared.Consts;
using System.ComponentModel.DataAnnotations;

namespace Senswave.Homes.Domain.Homes.Entities;

public class Home : AuditableEntity
{
    public Guid OwnerId { get; set; }
    
    public Guid? DataSourceId { get; set; }

    [Required]
    [MinLength(EntitiesConst.Names.MinLength)]
    [MaxLength(EntitiesConst.Names.MaxLength)]
    public string Name { get; set; }

    [MaxLength(EntitiesConst.Descriptions.MaxLength)]
    public string Description { get; set; }

    [MaxLength(EntitiesConst.Icons.NameLength)]
    public string Icon { get; set; }
    
    public Location? Location { get; set; }

    public ICollection<Room> Rooms { get; set; } = [];

    public ICollection<HomeSharing> HomeSharing { get; set; } = [];
}