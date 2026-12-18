using RentACar.Domain.Entities;

namespace RentACar.Application.Abstractions.Persistence;

public interface IVoziloRepository : IRepository<Vozilo>
{
    Task<Vozilo?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Vozilo>> SearchAsync(
        int? kategorijaVozilaId,
        DateOnly? slobodnoOd,
        DateOnly? slobodnoDo,
        CancellationToken cancellationToken = default);

    Task<bool> ExistsByRegistracijaAsync(
        string registracija,
        int? osimVoziloId = null,
        CancellationToken cancellationToken = default);

    Task<bool> HasRezervacijeAsync(int id, CancellationToken cancellationToken = default);
}
