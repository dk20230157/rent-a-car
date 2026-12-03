using MediatR;

namespace RentACar.Application.Features.Oprema.CreateEquipment;

/// <summary>Kreira dodatnu opremu i vraća njen Id.</summary>
public record CreateEquipmentCommand(string Naziv, decimal CenaPoDanu, int UkupnoKomada) : IRequest<int>;
