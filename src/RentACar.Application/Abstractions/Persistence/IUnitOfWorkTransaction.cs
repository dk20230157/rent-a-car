namespace RentACar.Application.Abstractions.Persistence;

/// <summary>
/// Transakcija nad bazom za slučaj kada jedan zahtev upisuje više puta (npr. Identity sam čuva korisnika,
/// a zatim Unit of Work čuva klijenta). Ako se <see cref="CommitAsync"/> ne pozove, sve se poništava.
/// </summary>
public interface IUnitOfWorkTransaction : IAsyncDisposable
{
    Task CommitAsync(CancellationToken cancellationToken = default);
}
