using RentACar.Domain.Entities;

namespace RentACar.Application.Abstractions.Persistence;

public interface IRezervacijaRepository : IRepository<Rezervacija>
{
    /// <summary>Rezervacija sa vozilom, klijentom i stavkama opreme.</summary>
    Task<Rezervacija?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Rezervacija>> GetByKlijentAsync(string klijentId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Rezervacija>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Da li vozilo ima rezervaciju koja se preklapa sa periodom [datumOd, datumDo).
    /// Period koji počinje tačno na dan završetka postojeće rezervacije nije preklapanje.
    /// </summary>
    Task<bool> HasOverlapAsync(
        int voziloId,
        DateOnly datumOd,
        DateOnly datumDo,
        CancellationToken cancellationToken = default);
}
