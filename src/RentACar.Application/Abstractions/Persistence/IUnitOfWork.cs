namespace RentACar.Application.Abstractions.Persistence;

/// <summary>
/// Jedinica rada: daje pristup repozitorijumima i jedina upisuje promene u bazu.
/// Sve promene napravljene kroz repozitorijume u okviru jednog zahteva čuvaju se zajedno,
/// u jednoj transakciji, pozivom <see cref="SaveChangesAsync"/>.
/// </summary>
public interface IUnitOfWork
{
    IKategorijaVozilaRepository KategorijeVozila { get; }
    IVoziloRepository Vozila { get; }
    IRezervacijaRepository Rezervacije { get; }
    IDodatnaOpremaRepository DodatnaOprema { get; }
    IKlijentRepository Klijenti { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Otvara transakciju koja obuhvata sve upise do <see cref="IUnitOfWorkTransaction.CommitAsync"/>,
    /// uključujući i one koje radi Identity (isti DbContext).
    /// </summary>
    Task<IUnitOfWorkTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default);
}
