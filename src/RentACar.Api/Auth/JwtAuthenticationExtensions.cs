using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using RentACar.Infrastructure.Identity;

namespace RentACar.Api.Auth;

public static class JwtAuthenticationExtensions
{
    /// <summary>
    /// Autentifikacija JWT tokenom iz zaglavlja "Authorization: Bearer {token}". Proverava se potpis
    /// (isti Jwt:Key kojim je token potpisan), issuer, audience i rok važenja.
    /// </summary>
    public static IServiceCollection AddJwtAuthentication(this IServiceCollection services)
    {
        services
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer();

        // Podešavanja se čitaju iz istog JwtOptions objekta koji koristi JwtTokenService (Infrastructure),
        // pa pravljenje i provera tokena ne mogu da koriste različit ključ, issuer ili audience.
        services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
            .Configure<IOptions<JwtOptions>>((bearer, jwtOptions) =>
            {
                var jwt = jwtOptions.Value;

                // Claim-ovi ostaju pod imenima iz tokena ("sub", "role"), bez prevođenja u duge .NET nazive.
                bearer.MapInboundClaims = false;

                bearer.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = jwt.Issuer,
                    ValidateAudience = true,
                    ValidAudience = jwt.Audience,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key)),
                    ValidateLifetime = true,
                    // Mala tolerancija za razliku u satovima servera (podrazumevano je 5 minuta).
                    ClockSkew = TimeSpan.FromSeconds(30),
                    NameClaimType = JwtClaimNazivi.KorisnikId,
                    // [Authorize(Roles = ...)] i User.IsInRole čitaju ulogu iz ovog claim-a.
                    RoleClaimType = JwtClaimNazivi.Uloga,
                };
            });

        return services;
    }
}
