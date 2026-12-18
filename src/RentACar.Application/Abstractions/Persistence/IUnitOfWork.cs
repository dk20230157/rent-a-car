namespace RentACar.Application.Abstractions.Persistence;

public interface IUnitOfWork
{
    IKategorijaVozilaRepository KategorijeVozila { get; }
    IVoziloRepository Vozila { get; }
    IRezervacijaRepository Rezervacije { get; }
    IDodatnaOpremaRepository DodatnaOprema { get; }
    IKlijentRepository Klijenti { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

    Task<IUnitOfWorkTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default);
}
