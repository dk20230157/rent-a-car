namespace RentACar.Application.Dtos.Rezervacije;

public record RezervacijaDto(
    int Id,
    DateOnly DatumOd,
    DateOnly DatumDo,
    string MestoPreuzimanja,
    decimal UkupnaCena,
    DateTime DatumKreiranja,
    int VoziloId,
    string Vozilo,
    string Registracija,
    string KlijentId,
    string Klijent,
    IReadOnlyList<RezervacijaOpremaDto> Oprema);

public record RezervacijaOpremaDto(int DodatnaOpremaId, string Naziv, int Kolicina, decimal CenaPoDanu);
