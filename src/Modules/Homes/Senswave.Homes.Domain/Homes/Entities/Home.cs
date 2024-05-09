using Senswave.Abstractions.Entities;
using Senswave.Homes.Domain.Homes.ValueObjects;

namespace Senswave.Homes.Domain.Homes.Entities;

public class Home : AuditableEntity
{
    public Guid OwnerId { get; set; }
    
    public Guid DefaultBrokerId { get; set; }
    
    public string Name { get; set; }
    
    public string Description { get; set; }
    
    public string Icon { get; set; }
    
    public Location? Location { get; set; }

    public ICollection<Room> Rooms { get; set; } = [];
}