using Microsoft.EntityFrameworkCore;
using RentACar.Application.Abstractions.Persistence;
using RentACar.Domain.Entities;

namespace RentACar.Infrastructure.Persistence.Repositories;

public class KlijentRepository : Repository<Klijent>, IKlijentRepository
{
    public KlijentRepository(RentACarDbContext db)
        : base(db)
    {
    }

    public Task<Klijent?> GetByIdAsync(string id, CancellationToken cancellationToken = default) =>
        Db.Klijenti.FirstOrDefaultAsync(k => k.Id == id, cancellationToken);
}
