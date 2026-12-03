using MediatR;
using RentACar.Domain.Entities;

namespace RentACar.Application.Features.Vozila.GetVehicleById;

public record GetVehicleByIdQuery(int Id) : IRequest<Vozilo>;
