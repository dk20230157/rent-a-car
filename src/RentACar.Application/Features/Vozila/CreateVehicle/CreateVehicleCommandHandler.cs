using MediatR;
using RentACar.Application.Abstractions.Persistence;
using RentACar.Application.Common.Exceptions;
using RentACar.Domain.Entities;

namespace RentACar.Application.Features.Vozila.CreateVehicle;

public class CreateVehicleCommandHandler : IRequestHandler<CreateVehicleCommand, int>
{
    private readonly IUnitOfWork _uow;

    public CreateVehicleCommandHandler(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public async Task<int> Handle(CreateVehicleCommand request, CancellationToken cancellationToken)
    {
        _ = await _uow.KategorijeVozila.GetByIdAsync(request.KategorijaVozilaId, cancellationToken)
            ?? throw new NotFoundException("Kategorija", request.KategorijaVozilaId);

        if (await _uow.Vozila.ExistsByRegistracijaAsync(request.Registracija, cancellationToken: cancellationToken))
        {
            throw new ConflictException($"Vozilo sa registracijom '{request.Registracija}' već postoji.");
        }

        // Validator garantuje da je popunjeno polje koje odgovara tipu vozila.
        Vozilo vozilo = request.Tip switch
        {
            TipVozila.Automobil => new Automobil { BrojSedista = request.BrojSedista!.Value },
            TipVozila.Kombi => new Kombi { Nosivost = request.Nosivost!.Value },
            _ => throw new ArgumentOutOfRangeException(nameof(request), request.Tip, "Nepoznat tip vozila."),
        };

        vozilo.Marka = request.Marka;
        vozilo.Model = request.Model;
        vozilo.Registracija = request.Registracija;
        vozilo.DnevnaCena = request.DnevnaCena;
        vozilo.KategorijaVozilaId = request.KategorijaVozilaId;

        _uow.Vozila.Add(vozilo);
        await _uow.SaveChangesAsync(cancellationToken);

        return vozilo.Id;
    }
}
