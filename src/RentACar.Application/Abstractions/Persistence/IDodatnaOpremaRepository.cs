using RentACar.Domain.Entities;

namespace RentACar.Application.Abstractions.Persistence;

public interface IDodatnaOpremaRepository : IRepository<DodatnaOprema>
{
    Task<DodatnaOprema?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<DodatnaOprema>> GetByIdsAsync(IEnumerable<int> ids, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<DodatnaOprema>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Ukupna količina date opreme u rezervacijama čiji se period preklapa sa [datumOd, datumDo).
    /// Dostupno = UkupnoKomada − ova vrednost.
    /// </summary>
    Task<int> GetRezervisanoKomadaAsync(
        int dodatnaOpremaId,
        DateOnly datumOd,
        DateOnly datumDo,
        CancellationToken cancellationToken = default);
}
