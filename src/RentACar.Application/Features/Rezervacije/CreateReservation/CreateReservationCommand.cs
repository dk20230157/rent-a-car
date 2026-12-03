using MediatR;

namespace RentACar.Application.Features.Rezervacije.CreateReservation;

/// <summary>
/// Kreira rezervaciju i vraća njen Id. <see cref="KlijentId"/> kasnije popunjava API iz JWT tokena,
/// a ne korisnik.
/// </summary>
public record CreateReservationCommand(
    string KlijentId,
    int VoziloId,
    DateOnly DatumOd,
    DateOnly DatumDo,
    IReadOnlyList<StavkaOpreme> Oprema) : IRequest<int>;

/// <summary>Jedna tražena oprema u rezervaciji.</summary>
public record StavkaOpreme(int DodatnaOpremaId, int Kolicina);
