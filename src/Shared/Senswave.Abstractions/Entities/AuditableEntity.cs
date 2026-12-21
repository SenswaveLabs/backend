namespace Senswave.Abstractions.Entities;

/// <summary>
/// An entity with audit dates. The database interceptor sets both dates when changes are saved.
/// </summary>
public abstract class AuditableEntity : Entity
{
    public DateTime UpdatedAtUtc { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}
