namespace RentACar.Application.Abstractions.Persistence;

public interface IRepository<TEntity>
    where TEntity : class
{
    void Add(TEntity entity);

    void Remove(TEntity entity);
}
