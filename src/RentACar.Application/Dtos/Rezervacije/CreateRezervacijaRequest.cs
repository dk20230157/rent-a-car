using RentACar.Application.Features.Rezervacije.CreateReservation;

namespace RentACar.Application.Dtos.Rezervacije;

/// <summary>
/// Telo zahteva POST /api/rezervacije. Nema KlijentId: klijent se ne zadaje u telu zahteva.
/// Oprema je opciona.
/// </summary>
public record CreateRezervacijaRequest(
    int VoziloId,
    DateOnly DatumOd,
    DateOnly DatumDo,
    IReadOnlyList<StavkaOpremeRequest>? Oprema)
{
    public CreateReservationCommand ToCommand(string klijentId) =>
        new(
            klijentId,
            VoziloId,
            DatumOd,
            DatumDo,
            (Oprema ?? []).Select(s => new StavkaOpreme(s.DodatnaOpremaId, s.Kolicina)).ToList());
}

public record StavkaOpremeRequest(int DodatnaOpremaId, int Kolicina);
