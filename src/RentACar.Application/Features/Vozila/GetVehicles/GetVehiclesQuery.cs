using MediatR;
using RentACar.Domain.Entities;

namespace RentACar.Application.Features.Vozila.GetVehicles;

/// <summary>
/// Pregled i pretraga vozila. Svi filteri su opcioni. Ako su zadati <see cref="SlobodnoOd"/> i
/// <see cref="SlobodnoDo"/>, vraćaju se samo vozila slobodna u periodu [SlobodnoOd, SlobodnoDo).
/// </summary>
public record GetVehiclesQuery(
    int? KategorijaVozilaId = null,
    DateOnly? SlobodnoOd = null,
    DateOnly? SlobodnoDo = null) : IRequest<IReadOnlyList<Vozilo>>;
