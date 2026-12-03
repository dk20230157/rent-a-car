using Microsoft.EntityFrameworkCore;
using RentACar.Application.Abstractions.Persistence;
using RentACar.Domain.Entities;

namespace RentACar.Infrastructure.Persistence.Repositories;

public class KategorijaVozilaRepository : Repository<KategorijaVozila>, IKategorijaVozilaRepository
{
    public KategorijaVozilaRepository(RentACarDbContext db)
        : base(db)
    {
    }

    public Task<KategorijaVozila?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        Db.KategorijeVozila.FirstOrDefaultAsync(k => k.Id == id, cancellationToken);

    public async Task<IReadOnlyList<KategorijaVozila>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await Db.KategorijeVozila
            .AsNoTracking()
            .OrderBy(k => k.Naziv)
            .ToListAsync(cancellationToken);

    public Task<bool> ExistsByNazivAsync(string naziv, CancellationToken cancellationToken = default) =>
        Db.KategorijeVozila.AnyAsync(k => k.Naziv == naziv, cancellationToken);

    public Task<bool> HasVozilaAsync(int id, CancellationToken cancellationToken = default) =>
        Db.Vozila.AnyAsync(v => v.KategorijaVozilaId == id, cancellationToken);
}
