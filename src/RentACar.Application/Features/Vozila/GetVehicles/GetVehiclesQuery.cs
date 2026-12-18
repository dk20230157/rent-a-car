using MediatR;
using RentACar.Domain.Entities;

namespace RentACar.Application.Features.Vozila.GetVehicles;

public record GetVehiclesQuery(
    int? KategorijaVozilaId = null,
    DateOnly? SlobodnoOd = null,
    DateOnly? SlobodnoDo = null) : IRequest<IReadOnlyList<Vozilo>>;
