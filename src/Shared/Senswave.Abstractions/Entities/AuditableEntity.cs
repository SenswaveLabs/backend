namespace Senswave.Abstractions.Entities;

public abstract class AuditableEntity : Entity
{
    public DateTime UpdatedAt { get; set; }
    public DateTime CreatedAt { get; set; }
}
