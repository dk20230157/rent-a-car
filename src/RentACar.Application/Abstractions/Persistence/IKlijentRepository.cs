using RentACar.Domain.Entities;

namespace RentACar.Application.Abstractions.Persistence;

public interface IKlijentRepository : IRepository<Klijent>
{
    Task<Klijent?> GetByIdAsync(string id, CancellationToken cancellationToken = default);
}
