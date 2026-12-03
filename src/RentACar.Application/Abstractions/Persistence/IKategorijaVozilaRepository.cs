using RentACar.Domain.Entities;

namespace RentACar.Application.Abstractions.Persistence;

public interface IKategorijaVozilaRepository : IRepository<KategorijaVozila>
{
    Task<KategorijaVozila?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<KategorijaVozila>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<bool> ExistsByNazivAsync(string naziv, CancellationToken cancellationToken = default);

    Task<bool> HasVozilaAsync(int id, CancellationToken cancellationToken = default);
}
