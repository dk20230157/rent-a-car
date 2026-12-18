using RentACar.Application.Abstractions.Persistence;

namespace RentACar.Infrastructure.Persistence;

public class UnitOfWork : IUnitOfWork
{
    private readonly RentACarDbContext _db;

    public UnitOfWork(
        RentACarDbContext db,
        IKategorijaVozilaRepository kategorijeVozila,
        IVoziloRepository vozila,
        IRezervacijaRepository rezervacije,
        IDodatnaOpremaRepository dodatnaOprema,
        IKlijentRepository klijenti)
    {
        _db = db;
        KategorijeVozila = kategorijeVozila;
        Vozila = vozila;
        Rezervacije = rezervacije;
        DodatnaOprema = dodatnaOprema;
        Klijenti = klijenti;
    }

    public IKategorijaVozilaRepository KategorijeVozila { get; }
    public IVoziloRepository Vozila { get; }
    public IRezervacijaRepository Rezervacije { get; }
    public IDodatnaOpremaRepository DodatnaOprema { get; }
    public IKlijentRepository Klijenti { get; }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        _db.SaveChangesAsync(cancellationToken);

    public async Task<IUnitOfWorkTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default) =>
        new UnitOfWorkTransaction(await _db.Database.BeginTransactionAsync(cancellationToken));
}
