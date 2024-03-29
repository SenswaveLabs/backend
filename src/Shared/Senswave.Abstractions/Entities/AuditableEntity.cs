namespace Senswave.Abstractions.Entities;

public abstract class AuditableEntity : Entity
{
    public DateTime UpdatedAt { get; set; }
    public DateTime EditedAt { get; set; }
}
