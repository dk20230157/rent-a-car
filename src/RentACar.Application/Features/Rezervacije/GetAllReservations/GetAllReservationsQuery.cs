using MediatR;
using RentACar.Domain.Entities;

namespace RentACar.Application.Features.Rezervacije.GetAllReservations;

public record GetAllReservationsQuery : IRequest<IReadOnlyList<Rezervacija>>;
