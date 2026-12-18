using MediatR;

namespace RentACar.Application.Features.Vozila.CreateVehicle;

public record CreateVehicleCommand(
    TipVozila Tip,
    string Marka,
    string Model,
    string Registracija,
    decimal DnevnaCena,
    int KategorijaVozilaId,
    int? BrojSedista,
    int? Nosivost) : IRequest<int>, IVoziloPodaci;
