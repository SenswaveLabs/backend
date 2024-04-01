namespace Senswave.Abstractions.Entities;

public abstract class AuditableEntity : Entity
{
    public DateTime UpdatedAtUtc { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}
