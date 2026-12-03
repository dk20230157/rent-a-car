using MediatR;
using RentACar.Application.Abstractions.Persistence;
using RentACar.Domain.Entities;

namespace RentACar.Application.Features.Rezervacije.GetAllReservations;

public class GetAllReservationsQueryHandler : IRequestHandler<GetAllReservationsQuery, IReadOnlyList<Rezervacija>>
{
    private readonly IUnitOfWork _uow;

    public GetAllReservationsQueryHandler(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public Task<IReadOnlyList<Rezervacija>> Handle(GetAllReservationsQuery request, CancellationToken cancellationToken) =>
        _uow.Rezervacije.GetAllAsync(cancellationToken);
}
