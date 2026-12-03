using MediatR;
using RentACar.Domain.Entities;

namespace RentACar.Application.Features.Rezervacije.GetMyReservations;

/// <summary>Rezervacije jednog klijenta. <see cref="KlijentId"/> kasnije popunjava API iz JWT tokena.</summary>
public record GetMyReservationsQuery(string KlijentId) : IRequest<IReadOnlyList<Rezervacija>>;
