using Microsoft.IdentityModel.JsonWebTokens;

namespace RentACar.Infrastructure.Identity;

public static class JwtClaimNazivi
{
    public const string KorisnikId = JwtRegisteredClaimNames.Sub;

    public const string Email = JwtRegisteredClaimNames.Email;

    public const string Uloga = "role";
}
