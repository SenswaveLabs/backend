using Senswave.Abstractions.Entities;
using Senswave.Users.Domain.Enums;

namespace Senswave.Users.Domain.Entity;

public class RemovedUser : AuditableEntity
{
    public Guid UserId { get; set; }

    public string Reason { get; set; } = string.Empty;

    public string TemporaryEmail { get; set; } = string.Empty;

    public string Salt { get; set; } = string.Empty;

    public string HashedEmail { get; set; } = string.Empty;

    public UserRemovalStatus Status { get; set; } = UserRemovalStatus.Pending;
}
