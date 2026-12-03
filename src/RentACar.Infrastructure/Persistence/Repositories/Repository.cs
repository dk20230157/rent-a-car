using RentACar.Application.Abstractions.Persistence;

namespace RentACar.Infrastructure.Persistence.Repositories;

/// <summary>
/// Osnovna implementacija. Ne poziva SaveChanges: to radi samo <see cref="UnitOfWork"/>.
/// </summary>
public abstract class Repository<TEntity> : IRepository<TEntity>
    where TEntity : class
{
    protected Repository(RentACarDbContext db)
    {
        Db = db;
    }

    protected RentACarDbContext Db { get; }

    public void Add(TEntity entity) => Db.Set<TEntity>().Add(entity);

    public void Remove(TEntity entity) => Db.Set<TEntity>().Remove(entity);
}
