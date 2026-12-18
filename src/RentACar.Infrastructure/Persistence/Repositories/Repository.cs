using RentACar.Application.Abstractions.Persistence;

namespace RentACar.Infrastructure.Persistence.Repositories;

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
