using MediatR;
using RentACar.Application.Abstractions.Persistence;
using RentACar.Domain.Entities;

namespace RentACar.Application.Features.Oprema.CreateEquipment;

public class CreateEquipmentCommandHandler : IRequestHandler<CreateEquipmentCommand, int>
{
    private readonly IUnitOfWork _uow;

    public CreateEquipmentCommandHandler(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public async Task<int> Handle(CreateEquipmentCommand request, CancellationToken cancellationToken)
    {
        var oprema = new DodatnaOprema
        {
            Naziv = request.Naziv,
            CenaPoDanu = request.CenaPoDanu,
            UkupnoKomada = request.UkupnoKomada,
        };

        _uow.DodatnaOprema.Add(oprema);
        await _uow.SaveChangesAsync(cancellationToken);

        return oprema.Id;
    }
}
