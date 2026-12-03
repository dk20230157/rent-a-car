using MediatR;
using RentACar.Application.Abstractions.Persistence;
using RentACar.Application.Common.Exceptions;
using RentACar.Domain.Entities;

namespace RentACar.Application.Features.Rezervacije.GetReservationById;

public class GetReservationByIdQueryHandler : IRequestHandler<GetReservationByIdQuery, Rezervacija>
{
    private readonly IUnitOfWork _uow;

    public GetReservationByIdQueryHandler(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public async Task<Rezervacija> Handle(GetReservationByIdQuery request, CancellationToken cancellationToken)
    {
        var rezervacija = await _uow.Rezervacije.GetByIdAsync(request.Id, cancellationToken);

        // Pravilo 7: klijent vidi samo svoje rezervacije. Tuđa se tretira kao nepostojeća (404).
        if (rezervacija is null || (request.KlijentId is not null && rezervacija.KlijentId != request.KlijentId))
        {
            throw new NotFoundException("Rezervacija", request.Id);
        }

        return rezervacija;
    }
}
