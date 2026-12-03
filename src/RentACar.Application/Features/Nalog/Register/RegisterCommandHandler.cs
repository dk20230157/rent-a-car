using FluentValidation;
using FluentValidation.Results;
using MediatR;
using RentACar.Application.Abstractions.Identity;
using RentACar.Application.Abstractions.Persistence;
using RentACar.Application.Common.Exceptions;
using RentACar.Domain.Constants;
using RentACar.Domain.Entities;

namespace RentACar.Application.Features.Nalog.Register;

/// <summary>
/// Pravi Identity korisnika sa ulogom Klijent i red u tabeli Klijenti sa istim Id-jem, sve u jednoj transakciji:
/// ako bilo koji korak ne uspe, ne ostaje ni korisnik bez klijenta ni klijent bez korisnika.
/// </summary>
public class RegisterCommandHandler : IRequestHandler<RegisterCommand, string>
{
    private readonly IUnitOfWork _uow;
    private readonly IIdentityService _identity;

    public RegisterCommandHandler(IUnitOfWork uow, IIdentityService identity)
    {
        _uow = uow;
        _identity = identity;
    }

    public async Task<string> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        if (await _identity.EmailPostojiAsync(request.Email, cancellationToken))
        {
            throw new ConflictException($"Nalog sa email adresom '{request.Email}' već postoji.");
        }

        await using var transakcija = await _uow.BeginTransactionAsync(cancellationToken);

        var rezultat = await _identity.KreirajKorisnikaAsync(
            request.Email, request.Lozinka, Uloge.Klijent, cancellationToken);

        if (rezultat.EmailZauzet)
        {
            throw new ConflictException($"Nalog sa email adresom '{request.Email}' već postoji.");
        }

        if (!rezultat.Uspeh)
        {
            // Npr. lozinka ne ispunjava pravila Identity-ja → 400, isto kao greške validatora.
            throw new ValidationException(
                rezultat.Greske.Select(g => new ValidationFailure(g.Polje, g.Poruka)));
        }

        _uow.Klijenti.Add(new Klijent
        {
            Id = rezultat.KorisnikId!,
            Email = request.Email,
            ImePrezime = request.ImePrezime,
        });
        await _uow.SaveChangesAsync(cancellationToken);

        await transakcija.CommitAsync(cancellationToken);

        return rezultat.KorisnikId!;
    }
}
