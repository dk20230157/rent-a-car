using RentACar.Domain.Entities;

namespace RentACar.Application.Abstractions.Persistence;

public interface IVoziloRepository : IRepository<Vozilo>
{
    /// <summary>Vozilo sa kategorijom.</summary>
    Task<Vozilo?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Vozila sa kategorijom. Filter po kategoriji je opcion. Ako su zadati i <paramref name="slobodnoOd"/>
    /// i <paramref name="slobodnoDo"/>, vraćaju se samo vozila bez rezervacije koja se preklapa sa tim periodom.
    /// </summary>
    Task<IReadOnlyList<Vozilo>> SearchAsync(
        int? kategorijaVozilaId,
        DateOnly? slobodnoOd,
        DateOnly? slobodnoDo,
        CancellationToken cancellationToken = default);

    /// <summary>Da li postoji vozilo sa datom registracijom, ne računajući vozilo <paramref name="osimVoziloId"/>.</summary>
    Task<bool> ExistsByRegistracijaAsync(
        string registracija,
        int? osimVoziloId = null,
        CancellationToken cancellationToken = default);

    Task<bool> HasRezervacijeAsync(int id, CancellationToken cancellationToken = default);
}
