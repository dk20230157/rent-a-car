using Microsoft.EntityFrameworkCore;
using RentACar.Application.Abstractions.Persistence;
using RentACar.Domain.Entities;

namespace RentACar.Infrastructure.Persistence.Repositories;

public class RezervacijaRepository : Repository<Rezervacija>, IRezervacijaRepository
{
    public RezervacijaRepository(RentACarDbContext db)
        : base(db)
    {
    }

    public Task<Rezervacija?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        WithDetails(Db.Rezervacije)
            .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Rezervacija>> GetByKlijentAsync(
        string klijentId,
        CancellationToken cancellationToken = default) =>
        await WithDetails(Db.Rezervacije.AsNoTracking())
            .Where(r => r.KlijentId == klijentId)
            .OrderByDescending(r => r.DatumOd)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Rezervacija>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await WithDetails(Db.Rezervacije.AsNoTracking())
            .OrderByDescending(r => r.DatumOd)
            .ToListAsync(cancellationToken);

    public Task<bool> HasOverlapAsync(
        int voziloId,
        DateOnly datumOd,
        DateOnly datumDo,
        CancellationToken cancellationToken = default) =>
        // Periodi su poluotvoreni [Od, Do): dan vraćanja ne zauzima vozilo,
        // pa nova rezervacija sme da počne tačno na dan završetka postojeće.
        Db.Rezervacije.AnyAsync(
            r => r.VoziloId == voziloId && r.DatumOd < datumDo && datumOd < r.DatumDo,
            cancellationToken);

    private static IQueryable<Rezervacija> WithDetails(IQueryable<Rezervacija> query) =>
        query
            .Include(r => r.Vozilo)
            .Include(r => r.Klijent)
            .Include(r => r.Oprema)
                .ThenInclude(ro => ro.DodatnaOprema);
}
