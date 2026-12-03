using MediatR;
using RentACar.Domain.Entities;

namespace RentACar.Application.Features.Rezervacije.GetReservationById;

/// <summary>
/// Jedna rezervacija sa vozilom, klijentom i opremom.
/// <see cref="KlijentId"/> je Id klijenta koji traži rezervaciju (API ga uzima iz JWT tokena);
/// <c>null</c> znači da traži administrator, koji vidi sve rezervacije.
/// </summary>
public record GetReservationByIdQuery(int Id, string? KlijentId) : IRequest<Rezervacija>;
