using MediatR;
using RentACar.Application.Abstractions.Persistence;
using RentACar.Domain.Entities;

namespace RentACar.Application.Features.Vozila.GetVehicles;

public class GetVehiclesQueryHandler : IRequestHandler<GetVehiclesQuery, IReadOnlyList<Vozilo>>
{
    private readonly IUnitOfWork _uow;

    public GetVehiclesQueryHandler(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public Task<IReadOnlyList<Vozilo>> Handle(GetVehiclesQuery request, CancellationToken cancellationToken) =>
        _uow.Vozila.SearchAsync(request.KategorijaVozilaId, request.SlobodnoOd, request.SlobodnoDo, cancellationToken);
}
