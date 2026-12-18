using RentACar.Domain.Entities;

namespace RentACar.Application.Abstractions.Persistence;

public interface IRezervacijaRepository : IRepository<Rezervacija>
{
    Task<Rezervacija?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Rezervacija>> GetByKlijentAsync(string klijentId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Rezervacija>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<bool> HasOverlapAsync(
        int voziloId,
        DateOnly datumOd,
        DateOnly datumDo,
        CancellationToken cancellationToken = default);

    /// <summary>Broj rezervacija klijenta koje nisu završene (DatumDo je danas ili kasnije).</summary>
    Task<int> CountAktivneAsync(string klijentId, DateOnly danas, CancellationToken cancellationToken = default);
}
