using MediatR;
using RentACar.Application.Abstractions.Persistence;
using RentACar.Domain.Entities;

namespace RentACar.Application.Features.Rezervacije.GetMyReservations;

public class GetMyReservationsQueryHandler : IRequestHandler<GetMyReservationsQuery, IReadOnlyList<Rezervacija>>
{
    private readonly IUnitOfWork _uow;

    public GetMyReservationsQueryHandler(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public Task<IReadOnlyList<Rezervacija>> Handle(GetMyReservationsQuery request, CancellationToken cancellationToken) =>
        _uow.Rezervacije.GetByKlijentAsync(request.KlijentId, cancellationToken);
}
