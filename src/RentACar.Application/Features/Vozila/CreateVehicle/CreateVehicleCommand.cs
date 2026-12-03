using MediatR;

namespace RentACar.Application.Features.Vozila.CreateVehicle;

/// <summary>
/// Kreira vozilo i vraća njegov Id. <see cref="BrojSedista"/> važi za automobil, <see cref="Nosivost"/> za kombi.
/// </summary>
public record CreateVehicleCommand(
    TipVozila Tip,
    string Marka,
    string Model,
    string Registracija,
    decimal DnevnaCena,
    int KategorijaVozilaId,
    int? BrojSedista,
    int? Nosivost) : IRequest<int>, IVoziloPodaci;
