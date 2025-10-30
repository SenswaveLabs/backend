using Senswave.Abstractions.Entities;

namespace Senswave.Users.Domain.Entity;

public sealed class TermsAndConditions : AuditableEntity
{
    public string Version { get; set; } = string.Empty;

    public string MarkdownContent { get; set; } = string.Empty;

    public DateTime EffectiveDate { get; set; } = DateTime.UtcNow;
}