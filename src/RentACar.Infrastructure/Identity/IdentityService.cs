using Microsoft.AspNetCore.Identity;
using RentACar.Application.Abstractions.Identity;

namespace RentACar.Infrastructure.Identity;

/// <summary>
/// Implementacija <see cref="IIdentityService"/> preko ASP.NET Core Identity-ja.
/// UserManager sam hešira lozinke i sam upisuje korisnika i ulogu u bazu (isti DbContext kao Unit of Work).
/// </summary>
public class IdentityService : IIdentityService
{
    private readonly UserManager<IdentityUser> _userManager;

    public IdentityService(UserManager<IdentityUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task<bool> EmailPostojiAsync(string email, CancellationToken cancellationToken = default) =>
        await _userManager.FindByEmailAsync(email) is not null;

    public async Task<KreiranjeKorisnikaRezultat> KreirajKorisnikaAsync(
        string email,
        string lozinka,
        string uloga,
        CancellationToken cancellationToken = default)
    {
        var korisnik = new IdentityUser { UserName = email, Email = email };

        var kreiranje = await _userManager.CreateAsync(korisnik, lozinka);
        if (!kreiranje.Succeeded)
        {
            var zauzet = kreiranje.Errors.Any(e =>
                e.Code is nameof(IdentityErrorDescriber.DuplicateEmail) or nameof(IdentityErrorDescriber.DuplicateUserName));

            var greske = kreiranje.Errors
                .Select(e => new IdentityGreska(e.Code.StartsWith("Password") ? "Lozinka" : "Email", e.Description))
                .ToList();

            return new KreiranjeKorisnikaRezultat(null, zauzet, greske);
        }

        var dodelaUloge = await _userManager.AddToRoleAsync(korisnik, uloga);
        if (!dodelaUloge.Succeeded)
        {
            // Uloge pravi seed; ako uloga ne postoji, to je greška podešavanja, ne korisnikova (→ 500, transakcija se poništava).
            throw new InvalidOperationException(
                $"Dodela uloge '{uloga}' nije uspela: {string.Join("; ", dodelaUloge.Errors.Select(e => e.Description))}");
        }

        return new KreiranjeKorisnikaRezultat(korisnik.Id, false, []);
    }

    public async Task<PrijavljeniKorisnik?> ProveriLozinkuAsync(
        string email,
        string lozinka,
        CancellationToken cancellationToken = default)
    {
        var korisnik = await _userManager.FindByEmailAsync(email);
        if (korisnik is null || !await _userManager.CheckPasswordAsync(korisnik, lozinka))
        {
            return null;
        }

        var uloge = await _userManager.GetRolesAsync(korisnik);
        return new PrijavljeniKorisnik(korisnik.Id, korisnik.Email!, uloge.ToList());
    }
}
