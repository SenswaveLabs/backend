using Senswave.Abstractions.Persistence;
using Senswave.Automations.Domain.Entities;

namespace Senswave.Automations.Domain.Repositories;

public interface IAutomationUnitOfWork : IUnitOfWork
{
    Task<Result<Automation>> LockAutomation(Guid automationId, CancellationToken cancellationToken);

    /// <summary>
    /// Locks the home until the transaction ends and reads its run counter again. Always lock the
    /// automation first, so all transactions lock rows in the same order and cannot deadlock.
    /// </summary>
    Task LockHome(HomeReference home, CancellationToken cancellationToken);
}
