using MediatR;

namespace RentACar.Application.Features.Rezervacije.CreateReservation;

public record CreateReservationCommand(
    string KlijentId,
    int VoziloId,
    DateOnly DatumOd,
    DateOnly DatumDo,
    string MestoPreuzimanja,
    IReadOnlyList<StavkaOpreme> Oprema) : IRequest<int>;

public record StavkaOpreme(int DodatnaOpremaId, int Kolicina);
