using MediatR;
using RentACar.Application.Abstractions.Persistence;
using RentACar.Application.Common.Exceptions;
using RentACar.Domain.Entities;

namespace RentACar.Application.Features.Vozila.UpdateVehicle;

public class UpdateVehicleCommandHandler : IRequestHandler<UpdateVehicleCommand>
{
    private readonly IUnitOfWork _uow;

    public UpdateVehicleCommandHandler(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public async Task Handle(UpdateVehicleCommand request, CancellationToken cancellationToken)
    {
        var vozilo = await _uow.Vozila.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException("Vozilo", request.Id);

        _ = await _uow.KategorijeVozila.GetByIdAsync(request.KategorijaVozilaId, cancellationToken)
            ?? throw new NotFoundException("Kategorija", request.KategorijaVozilaId);

        if (await _uow.Vozila.ExistsByRegistracijaAsync(request.Registracija, request.Id, cancellationToken))
        {
            throw new ConflictException($"Vozilo sa registracijom '{request.Registracija}' već postoji.");
        }

        // TPH: tip (podklasa) postojećeg reda ne može da se promeni.
        switch (vozilo)
        {
            case Automobil automobil when request.Tip == TipVozila.Automobil:
                automobil.BrojSedista = request.BrojSedista!.Value;
                break;
            case Kombi kombi when request.Tip == TipVozila.Kombi:
                kombi.Nosivost = request.Nosivost!.Value;
                break;
            default:
                throw new ConflictException($"Tip vozila se ne može menjati (vozilo je {vozilo.GetType().Name}).");
        }

        vozilo.Marka = request.Marka;
        vozilo.Model = request.Model;
        vozilo.Registracija = request.Registracija;
        // Pravilo 4: nova dnevna cena ne menja UkupnaCena postojećih rezervacija (ona je sačuvana).
        vozilo.DnevnaCena = request.DnevnaCena;
        vozilo.KategorijaVozilaId = request.KategorijaVozilaId;

        await _uow.SaveChangesAsync(cancellationToken);
    }
}
