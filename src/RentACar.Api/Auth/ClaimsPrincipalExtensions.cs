using System.Security.Claims;
using RentACar.Infrastructure.Identity;

namespace RentACar.Api.Auth;

public static class ClaimsPrincipalExtensions
{
    public static string GetKorisnikId(this ClaimsPrincipal user) =>
        user.FindFirstValue(JwtClaimNazivi.KorisnikId)
            ?? throw new InvalidOperationException("Token nema Id korisnika (claim 'sub').");
}
