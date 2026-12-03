namespace RentACar.Application.Dtos.Rezervacije;

/// <summary>
/// Rezervacija u odgovoru. <see cref="UkupnaCena"/> i cene opreme su sačuvane vrednosti iz trenutka rezervacije.
/// </summary>
public record RezervacijaDto(
    int Id,
    DateOnly DatumOd,
    DateOnly DatumDo,
    decimal UkupnaCena,
    DateTime DatumKreiranja,
    int VoziloId,
    string Vozilo,
    string Registracija,
    string KlijentId,
    string Klijent,
    IReadOnlyList<RezervacijaOpremaDto> Oprema);

/// <summary>Stavka opreme u rezervaciji; <see cref="CenaPoDanu"/> je cena u trenutku rezervacije.</summary>
public record RezervacijaOpremaDto(int DodatnaOpremaId, string Naziv, int Kolicina, decimal CenaPoDanu);
