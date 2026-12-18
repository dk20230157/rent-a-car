using RentACar.Application.Features.Oprema.CreateEquipment;

namespace RentACar.Application.Dtos.Oprema;

public record CreateOpremaRequest(string Naziv, decimal CenaPoDanu, int UkupnoKomada)
{
    public CreateEquipmentCommand ToCommand() => new(Naziv, CenaPoDanu, UkupnoKomada);
}
