using MediatR;
using RentACar.Domain.Entities;

namespace RentACar.Application.Features.Rezervacije.GetAllReservations;

/// <summary>Sve rezervacije (samo za administratora; ulogu kasnije proverava API).</summary>
public record GetAllReservationsQuery : IRequest<IReadOnlyList<Rezervacija>>;
