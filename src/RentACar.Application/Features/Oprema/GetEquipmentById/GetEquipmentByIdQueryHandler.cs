using MediatR;
using RentACar.Application.Abstractions.Persistence;
using RentACar.Application.Common.Exceptions;
using RentACar.Domain.Entities;

namespace RentACar.Application.Features.Oprema.GetEquipmentById;

public class GetEquipmentByIdQueryHandler : IRequestHandler<GetEquipmentByIdQuery, DodatnaOprema>
{
    private readonly IUnitOfWork _uow;

    public GetEquipmentByIdQueryHandler(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public async Task<DodatnaOprema> Handle(GetEquipmentByIdQuery request, CancellationToken cancellationToken) =>
        await _uow.DodatnaOprema.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException("Dodatna oprema", request.Id);
}
