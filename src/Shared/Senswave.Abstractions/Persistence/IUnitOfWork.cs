namespace Senswave.Abstractions.Persistence;

public interface IUnitOfWork
{
    Task<IUnitOfWorkTransaction> Begin(CancellationToken cancellationToken);

    Task Save(CancellationToken cancellationToken);
}

/// <summary>
/// One database transaction. Disposing it without <see cref="Commit"/> rolls everything back and
/// forgets the changes of the loaded entities.
/// </summary>
public interface IUnitOfWorkTransaction : IAsyncDisposable
{
    Task Commit(CancellationToken cancellationToken);

    Task Rollback(CancellationToken cancellationToken);

    Task CreateSavepoint(string name, CancellationToken cancellationToken);

    Task RollbackToSavepoint(string name, CancellationToken cancellationToken);
}
