using MediatR;
using RentACar.Application.Abstractions.Persistence;
using RentACar.Domain.Entities;

namespace RentACar.Application.Features.Oprema.GetEquipment;

public class GetEquipmentQueryHandler : IRequestHandler<GetEquipmentQuery, IReadOnlyList<DodatnaOprema>>
{
    private readonly IUnitOfWork _uow;

    public GetEquipmentQueryHandler(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public Task<IReadOnlyList<DodatnaOprema>> Handle(GetEquipmentQuery request, CancellationToken cancellationToken) =>
        _uow.DodatnaOprema.GetAllAsync(cancellationToken);
}
