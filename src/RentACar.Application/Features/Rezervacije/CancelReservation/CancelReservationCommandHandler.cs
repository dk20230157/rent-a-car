using MediatR;
using RentACar.Application.Abstractions.Persistence;
using RentACar.Application.Common.Exceptions;

namespace RentACar.Application.Features.Rezervacije.CancelReservation;

public class CancelReservationCommandHandler : IRequestHandler<CancelReservationCommand>
{
    private readonly IUnitOfWork _uow;

    public CancelReservationCommandHandler(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public async Task Handle(CancelReservationCommand request, CancellationToken cancellationToken)
    {
        var rezervacija = await _uow.Rezervacije.GetByIdAsync(request.RezervacijaId, cancellationToken);

        // Tuđa rezervacija se tretira kao nepostojeća (404), da se ne otkriva da postoji.
        if (rezervacija is null || rezervacija.KlijentId != request.KlijentId)
        {
            throw new NotFoundException("Rezervacija", request.RezervacijaId);
        }

        // Stavke opreme (RezervacijaOprema) se brišu zajedno sa rezervacijom (Cascade).
        _uow.Rezervacije.Remove(rezervacija);
        await _uow.SaveChangesAsync(cancellationToken);
    }
}
