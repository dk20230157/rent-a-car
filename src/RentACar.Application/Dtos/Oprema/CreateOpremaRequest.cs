using RentACar.Application.Features.Oprema.CreateEquipment;

namespace RentACar.Application.Dtos.Oprema;

/// <summary>Telo zahteva POST /api/oprema.</summary>
public record CreateOpremaRequest(string Naziv, decimal CenaPoDanu, int UkupnoKomada)
{
    public CreateEquipmentCommand ToCommand() => new(Naziv, CenaPoDanu, UkupnoKomada);
}
