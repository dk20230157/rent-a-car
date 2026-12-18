using MediatR;

namespace RentACar.Application.Features.Vozila.UpdateVehicle;

public record UpdateVehicleCommand(
    int Id,
    TipVozila Tip,
    string Marka,
    string Model,
    string Registracija,
    decimal DnevnaCena,
    int KategorijaVozilaId,
    int? BrojSedista,
    int? Nosivost) : IRequest, IVoziloPodaci;
