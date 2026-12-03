using Microsoft.EntityFrameworkCore;
using RentACar.Application.Abstractions.Persistence;
using RentACar.Domain.Entities;

namespace RentACar.Infrastructure.Persistence.Repositories;

public class VoziloRepository : Repository<Vozilo>, IVoziloRepository
{
    public VoziloRepository(RentACarDbContext db)
        : base(db)
    {
    }

    public Task<Vozilo?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        Db.Vozila
            .Include(v => v.KategorijaVozila)
            .FirstOrDefaultAsync(v => v.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Vozilo>> SearchAsync(
        int? kategorijaVozilaId,
        DateOnly? slobodnoOd,
        DateOnly? slobodnoDo,
        CancellationToken cancellationToken = default)
    {
        var query = Db.Vozila
            .AsNoTracking()
            .Include(v => v.KategorijaVozila)
            .AsQueryable();

        if (kategorijaVozilaId is { } kategorijaId)
        {
            query = query.Where(v => v.KategorijaVozilaId == kategorijaId);
        }

        if (slobodnoOd is { } od && slobodnoDo is { } @do)
        {
            // Isti uslov preklapanja kao u RezervacijaRepository.HasOverlapAsync.
            query = query.Where(v => !v.Rezervacije.Any(r => r.DatumOd < @do && od < r.DatumDo));
        }

        return await query
            .OrderBy(v => v.Marka)
            .ThenBy(v => v.Model)
            .ToListAsync(cancellationToken);
    }

    public Task<bool> ExistsByRegistracijaAsync(
        string registracija,
        int? osimVoziloId = null,
        CancellationToken cancellationToken = default) =>
        Db.Vozila.AnyAsync(
            v => v.Registracija == registracija && (osimVoziloId == null || v.Id != osimVoziloId),
            cancellationToken);

    public Task<bool> HasRezervacijeAsync(int id, CancellationToken cancellationToken = default) =>
        Db.Rezervacije.AnyAsync(r => r.VoziloId == id, cancellationToken);
}
