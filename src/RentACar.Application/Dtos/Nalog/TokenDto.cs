namespace RentACar.Application.Dtos.Nalog;

public record TokenDto(
    string Token,
    DateTimeOffset IsticeU,
    string KorisnikId,
    string Email,
    IReadOnlyList<string> Uloge);
