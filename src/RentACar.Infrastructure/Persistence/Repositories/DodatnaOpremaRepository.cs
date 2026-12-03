using Microsoft.EntityFrameworkCore;
using RentACar.Application.Abstractions.Persistence;
using RentACar.Domain.Entities;

namespace RentACar.Infrastructure.Persistence.Repositories;

public class DodatnaOpremaRepository : Repository<DodatnaOprema>, IDodatnaOpremaRepository
{
    public DodatnaOpremaRepository(RentACarDbContext db)
        : base(db)
    {
    }

    public Task<DodatnaOprema?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        Db.DodatnaOprema.FirstOrDefaultAsync(o => o.Id == id, cancellationToken);

    public async Task<IReadOnlyList<DodatnaOprema>> GetByIdsAsync(
        IEnumerable<int> ids,
        CancellationToken cancellationToken = default)
    {
        var lista = ids.Distinct().ToList();

        return await Db.DodatnaOprema
            .Where(o => lista.Contains(o.Id))
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<DodatnaOprema>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await Db.DodatnaOprema
            .AsNoTracking()
            .OrderBy(o => o.Naziv)
            .ToListAsync(cancellationToken);

    public async Task<int> GetRezervisanoKomadaAsync(
        int dodatnaOpremaId,
        DateOnly datumOd,
        DateOnly datumDo,
        CancellationToken cancellationToken = default) =>
        // Isti uslov preklapanja kao u RezervacijaRepository.HasOverlapAsync.
        await Db.RezervacijeOprema
            .Where(ro => ro.DodatnaOpremaId == dodatnaOpremaId
                && ro.Rezervacija.DatumOd < datumDo
                && datumOd < ro.Rezervacija.DatumDo)
            .SumAsync(ro => ro.Kolicina, cancellationToken);
}
