using Senswave.Abstractions.Entities;

namespace Senswave.Homes.Domain.Homes.Entities;

public class Room : Entity
{
    public Home Home { get; set; }
    public string Name { get; set; }
}
