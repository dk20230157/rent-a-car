using MediatR;
using RentACar.Application.Abstractions.Persistence;
using RentACar.Application.Common.Exceptions;
using RentACar.Domain.Entities;

namespace RentACar.Application.Features.Vozila.GetVehicleById;

public class GetVehicleByIdQueryHandler : IRequestHandler<GetVehicleByIdQuery, Vozilo>
{
    private readonly IUnitOfWork _uow;

    public GetVehicleByIdQueryHandler(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public async Task<Vozilo> Handle(GetVehicleByIdQuery request, CancellationToken cancellationToken) =>
        await _uow.Vozila.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException("Vozilo", request.Id);
}
