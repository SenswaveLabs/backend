using Senswave.Abstractions.Entities;
using Senswave.Homes.Domain.Homes.Entities;
using Senswave.Shared.Entities;
using System.ComponentModel.DataAnnotations;

namespace Senswave.Homes.Domain.Rooms.Entities;

public class Room : Entity
{
    public Guid HomeId { get; set; }

    public Home Home { get; set; }

    [Required]
    [MinLength(EntitiesConst.Names.MinLength)]
    [MaxLength(EntitiesConst.Names.MaxLength)]
    public string Name { get; set; }
}
