namespace RentACar.Application.Abstractions.Persistence;

/// <summary>
/// Zajedničke operacije svih repozitorijuma. Repozitorijum samo menja stanje u memoriji;
/// promene se upisuju u bazu tek pozivom <see cref="IUnitOfWork.SaveChangesAsync"/>.
/// </summary>
public interface IRepository<TEntity>
    where TEntity : class
{
    void Add(TEntity entity);

    void Remove(TEntity entity);
}
