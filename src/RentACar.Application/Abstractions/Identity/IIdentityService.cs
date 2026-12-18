namespace RentACar.Application.Abstractions.Identity;

public interface IIdentityService
{
    Task<bool> EmailPostojiAsync(string email, CancellationToken cancellationToken = default);

    Task<KreiranjeKorisnikaRezultat> KreirajKorisnikaAsync(
        string email,
        string lozinka,
        string uloga,
        CancellationToken cancellationToken = default);

    Task<PrijavljeniKorisnik?> ProveriLozinkuAsync(
        string email,
        string lozinka,
        CancellationToken cancellationToken = default);
}

public record KreiranjeKorisnikaRezultat(string? KorisnikId, bool EmailZauzet, IReadOnlyList<IdentityGreska> Greske)
{
    public bool Uspeh => KorisnikId is not null;
}

public record IdentityGreska(string Polje, string Poruka);

public record PrijavljeniKorisnik(string Id, string Email, IReadOnlyList<string> Uloge);
