using MediatR;
using RentACar.Domain.Entities;

namespace RentACar.Application.Features.Rezervacije.GetMyReservations;

public record GetMyReservationsQuery(string KlijentId) : IRequest<IReadOnlyList<Rezervacija>>;
