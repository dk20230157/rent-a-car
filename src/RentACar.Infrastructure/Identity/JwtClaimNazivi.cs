using Microsoft.IdentityModel.JsonWebTokens;

namespace RentACar.Infrastructure.Identity;

/// <summary>Nazivi podataka (claim-ova) u tokenu; isti se koriste pri pravljenju i pri čitanju tokena.</summary>
public static class JwtClaimNazivi
{
    /// <summary>Id korisnika (standardni claim "sub").</summary>
    public const string KorisnikId = JwtRegisteredClaimNames.Sub;

    public const string Email = JwtRegisteredClaimNames.Email;

    /// <summary>Uloga ("Admin" ili "Klijent"); jedan claim po ulozi.</summary>
    public const string Uloga = "role";
}
