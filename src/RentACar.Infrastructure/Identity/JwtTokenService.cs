using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using RentACar.Application.Abstractions.Identity;

namespace RentACar.Infrastructure.Identity;

/// <summary>Pravi JWT potpisan HMAC-SHA256 ključem iz konfiguracije.</summary>
public class JwtTokenService : ITokenService
{
    private readonly JwtOptions _options;
    private readonly TimeProvider _timeProvider;

    public JwtTokenService(IOptions<JwtOptions> options, TimeProvider timeProvider)
    {
        _options = options.Value;
        _timeProvider = timeProvider;
    }

    public TokenRezultat KreirajToken(PrijavljeniKorisnik korisnik)
    {
        var sada = _timeProvider.GetUtcNow();
        var isticeU = sada.AddMinutes(_options.TrajanjeMinuta);

        var claims = new List<Claim>
        {
            new(JwtClaimNazivi.KorisnikId, korisnik.Id),
            new(JwtClaimNazivi.Email, korisnik.Email),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
        };
        claims.AddRange(korisnik.Uloge.Select(uloga => new Claim(JwtClaimNazivi.Uloga, uloga)));

        var kljuc = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.Key));

        var opis = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Issuer = _options.Issuer,
            Audience = _options.Audience,
            IssuedAt = sada.UtcDateTime,
            NotBefore = sada.UtcDateTime,
            Expires = isticeU.UtcDateTime,
            SigningCredentials = new SigningCredentials(kljuc, SecurityAlgorithms.HmacSha256),
        };

        return new TokenRezultat(new JsonWebTokenHandler().CreateToken(opis), isticeU);
    }
}
