using RentACar.Application.Features.Vozila;

namespace RentACar.Application.Dtos.Vozila;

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
