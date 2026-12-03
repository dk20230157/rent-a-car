namespace RentACar.Application.Abstractions.Identity;

/// <summary>
/// Rad sa korisničkim nalozima (ASP.NET Core Identity). Implementacija je u Infrastructure,
/// pa Application ne zavisi od Identity paketa.
/// </summary>
public interface IIdentityService
{
    Task<bool> EmailPostojiAsync(string email, CancellationToken cancellationToken = default);

    /// <summary>Pravi korisnika sa heširanom lozinkom i dodeljuje mu ulogu.</summary>
    Task<KreiranjeKorisnikaRezultat> KreirajKorisnikaAsync(
        string email,
        string lozinka,
        string uloga,
        CancellationToken cancellationToken = default);

    /// <summary>Korisnik sa ulogama ako su email i lozinka ispravni, inače <c>null</c>.</summary>
    Task<PrijavljeniKorisnik?> ProveriLozinkuAsync(
        string email,
        string lozinka,
        CancellationToken cancellationToken = default);
}

/// <summary>
/// Ishod kreiranja korisnika. <see cref="Greske"/> su pravila Identity-ja koja nisu ispunjena
/// (npr. lozinka bez cifre); <see cref="EmailZauzet"/> znači da nalog sa tim email-om već postoji.
/// </summary>
public record KreiranjeKorisnikaRezultat(string? KorisnikId, bool EmailZauzet, IReadOnlyList<IdentityGreska> Greske)
{
    public bool Uspeh => KorisnikId is not null;
}

/// <summary>Greška Identity-ja vezana za polje zahteva ("Email" ili "Lozinka").</summary>
public record IdentityGreska(string Polje, string Poruka);

public record PrijavljeniKorisnik(string Id, string Email, IReadOnlyList<string> Uloge);
