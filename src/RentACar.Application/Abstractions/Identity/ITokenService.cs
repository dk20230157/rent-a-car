namespace RentACar.Application.Abstractions.Identity;

public interface ITokenService
{
    TokenRezultat KreirajToken(PrijavljeniKorisnik korisnik);
}

public record TokenRezultat(string Token, DateTimeOffset IsticeU);
