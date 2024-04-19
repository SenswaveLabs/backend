using Senswave.Abstractions.Entities;
using Senswave.Homes.Domain.Homes.ValueObjects;

namespace Senswave.Homes.Domain.Homes.Entities;

public class Home: AuditableEntity
{
    // User Id that creates and has fully access to Home
    public string OwnerId { get; set; }
    
    // BrokerConnection id that handle house devices
    public Guid DefaultBrokerId { get; set; }
    
    public string Name { get; set; }
    
    public string Description { get; set; }
    
    /* TODO: Do not exactly what it should be ? URL to Icon found in the web ? Maybe I can store path to file
                store in the db */
    public string Icon { get; set; }
    
    // For connecting database tables
    public Guid LocationId { get; set; }
    public Location Location { get; set; }
}