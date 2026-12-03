using RentACar.Application.Features.Vozila;

namespace RentACar.Application.Dtos.Vozila;

/// <summary>
/// Vozilo u odgovoru. <see cref="BrojSedista"/> je popunjen samo za automobil, <see cref="Nosivost"/> samo za kombi.
/// </summary>
public record VoziloDto(
    int Id,
    TipVozila Tip,
    string Marka,
    string Model,
    string Registracija,
    decimal DnevnaCena,
    int KategorijaVozilaId,
    string KategorijaNaziv,
    int? BrojSedista,
    int? Nosivost);
