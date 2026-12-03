using MediatR;
using RentACar.Application.Abstractions.Persistence;
using RentACar.Application.Common.Exceptions;

namespace RentACar.Application.Features.Vozila.DeleteVehicle;

public class DeleteVehicleCommandHandler : IRequestHandler<DeleteVehicleCommand>
{
    private readonly IUnitOfWork _uow;

    public DeleteVehicleCommandHandler(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public async Task Handle(DeleteVehicleCommand request, CancellationToken cancellationToken)
    {
        var vozilo = await _uow.Vozila.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException("Vozilo", request.Id);

        // Pravilo 6: vozilo koje ima rezervacije ne može da se obriše.
        if (await _uow.Vozila.HasRezervacijeAsync(request.Id, cancellationToken))
        {
            throw new ConflictException($"Vozilo '{vozilo.Registracija}' ima rezervacije i ne može da se obriše.");
        }

        _uow.Vozila.Remove(vozilo);
        await _uow.SaveChangesAsync(cancellationToken);
    }
}
