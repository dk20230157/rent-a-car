using System.Security.Claims;
using RentACar.Infrastructure.Identity;

namespace RentACar.Api.Auth;

public static class ClaimsPrincipalExtensions
{
    /// <summary>
    /// Id prijavljenog korisnika iz tokena (claim "sub"). Poziva se samo u akcijama sa [Authorize],
    /// pa token sigurno postoji i potpis mu je proveren.
    /// </summary>
    public static string GetKorisnikId(this ClaimsPrincipal user) =>
        user.FindFirstValue(JwtClaimNazivi.KorisnikId)
            ?? throw new InvalidOperationException("Token nema Id korisnika (claim 'sub').");
}
