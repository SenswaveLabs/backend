using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Senswave.Abstractions.Persistence;

namespace Senswave.Infrastructure.Persistence;

public abstract class EfUnitOfWork<TContext>(TContext context) : IUnitOfWork
    where TContext : DbContext
{
    protected TContext Context => context;

    public async Task<IUnitOfWorkTransaction> Begin(CancellationToken cancellationToken)
        => new Transaction(context, await context.Database.BeginTransactionAsync(cancellationToken));

    public Task Save(CancellationToken cancellationToken) => context.SaveChangesAsync(cancellationToken);

    private sealed class Transaction(TContext context, IDbContextTransaction transaction) : IUnitOfWorkTransaction
    {
        private bool _completed;

        public async Task Commit(CancellationToken cancellationToken)
        {
            await transaction.CommitAsync(cancellationToken);
            _completed = true;
        }

        public async Task Rollback(CancellationToken cancellationToken)
        {
            await transaction.RollbackAsync(cancellationToken);
            Forget();
        }

        public Task CreateSavepoint(string name, CancellationToken cancellationToken)
            => transaction.CreateSavepointAsync(name, cancellationToken);

        public Task RollbackToSavepoint(string name, CancellationToken cancellationToken)
            => transaction.RollbackToSavepointAsync(name, cancellationToken);

        public async ValueTask DisposeAsync()
        {
            await transaction.DisposeAsync();

            if (!_completed)
                Forget();
        }

        // The loaded entities still hold the changes that were rolled back. Without this the next
        // save on the same context would write them.
        private void Forget()
        {
            _completed = true;
            context.ChangeTracker.Clear();
        }
    }
}
