using MediatR;
using RentACar.Domain.Entities;

namespace RentACar.Application.Features.Rezervacije.GetReservationById;

public record GetReservationByIdQuery(int Id, string? KlijentId) : IRequest<Rezervacija>;
