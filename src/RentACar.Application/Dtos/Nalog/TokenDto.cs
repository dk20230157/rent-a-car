namespace RentACar.Application.Dtos.Nalog;

/// <summary>
/// Odgovor na prijavu. <see cref="Token"/> se šalje u zaglavlju svakog sledećeg zahteva:
/// <c>Authorization: Bearer {token}</c>.
/// </summary>
public record TokenDto(
    string Token,
    DateTimeOffset IsticeU,
    string KorisnikId,
    string Email,
    IReadOnlyList<string> Uloge);
