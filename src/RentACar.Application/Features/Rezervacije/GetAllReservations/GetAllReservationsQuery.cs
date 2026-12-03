using MediatR;
using RentACar.Domain.Entities;

namespace RentACar.Application.Features.Rezervacije.GetAllReservations;

/// <summary>Sve rezervacije (samo za administratora; ulogu proverava API, [Authorize(Roles = Admin)]).</summary>
public record GetAllReservationsQuery : IRequest<IReadOnlyList<Rezervacija>>;
