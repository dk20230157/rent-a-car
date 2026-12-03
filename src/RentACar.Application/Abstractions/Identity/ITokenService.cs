namespace RentACar.Application.Abstractions.Identity;

/// <summary>Pravi pristupni token (JWT) za prijavljenog korisnika. Implementacija je u Infrastructure.</summary>
public interface ITokenService
{
    TokenRezultat KreirajToken(PrijavljeniKorisnik korisnik);
}

public record TokenRezultat(string Token, DateTimeOffset IsticeU);
