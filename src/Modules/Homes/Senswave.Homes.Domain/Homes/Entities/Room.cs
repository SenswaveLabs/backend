using Senswave.Abstractions.Entities;
using Senswave.Shared.Consts;
using System.ComponentModel.DataAnnotations;

namespace Senswave.Homes.Domain.Homes.Entities;

public class Room : Entity
{
    public Home Home { get; set; }

    [Required]
    [MinLength(EntitiesConst.Names.MinLength)]
    [MaxLength(EntitiesConst.Names.MaxLength)]
    public string Name { get; set; }
}
