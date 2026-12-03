using Microsoft.EntityFrameworkCore.Storage;
using RentACar.Application.Abstractions.Persistence;

namespace RentACar.Infrastructure.Persistence;

/// <summary>Omotač oko EF Core transakcije. Dispose bez Commit-a poništava sve upise (rollback).</summary>
internal sealed class UnitOfWorkTransaction : IUnitOfWorkTransaction
{
    private readonly IDbContextTransaction _transaction;

    public UnitOfWorkTransaction(IDbContextTransaction transaction)
    {
        _transaction = transaction;
    }

    public Task CommitAsync(CancellationToken cancellationToken = default) =>
        _transaction.CommitAsync(cancellationToken);

    public ValueTask DisposeAsync() => _transaction.DisposeAsync();
}
