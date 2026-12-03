using MediatR;

namespace RentACar.Application.Features.Rezervacije.CancelReservation;

/// <summary>
/// Klijent otkazuje svoju rezervaciju. <see cref="KlijentId"/> kasnije popunjava API iz JWT tokena.
/// </summary>
public record CancelReservationCommand(int RezervacijaId, string KlijentId) : IRequest;
