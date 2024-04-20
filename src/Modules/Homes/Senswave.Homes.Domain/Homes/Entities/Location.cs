using Senswave.Abstractions.Entities;
using Senswave.Homes.Domain.Homes.ValueObjects;

namespace Senswave.Homes.Domain.Homes.Entities;

public class Location: AuditableEntity
{
    public String Country { get; set; }
    
    public String City { get; set; }
    
    public String Street { get; set; }
    
    public String HouseNumber { get; set; }
    
    public GeographicLocalisation GeographicLocalisation { get; set; }
    
    // Reference to Home (one - one relationship)
    public Home Home { get; set; }
    public Guid HomeId { get; set; }
    
}