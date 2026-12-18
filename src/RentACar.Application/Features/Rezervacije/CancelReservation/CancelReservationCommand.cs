using MediatR;

namespace RentACar.Application.Features.Rezervacije.CancelReservation;

public record CancelReservationCommand(int RezervacijaId, string KlijentId) : IRequest;
