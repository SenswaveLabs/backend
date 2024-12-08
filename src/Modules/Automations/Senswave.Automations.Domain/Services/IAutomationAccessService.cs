using Senswave.Abstractions.Resulting;

namespace Senswave.Automations.Domain.Services;

public interface IAutomationAccessService
{
    public Task<Result> IsOwner(Guid homeId, Guid userId, CancellationToken cancellationToken);
}