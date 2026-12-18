using MediatR;

namespace RentACar.Application.Features.Oprema.CreateEquipment;

public record CreateEquipmentCommand(string Naziv, decimal CenaPoDanu, int UkupnoKomada) : IRequest<int>;
