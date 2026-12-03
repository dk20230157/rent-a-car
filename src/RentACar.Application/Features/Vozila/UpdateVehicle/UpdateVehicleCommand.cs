using MediatR;

namespace RentACar.Application.Features.Vozila.UpdateVehicle;

/// <summary>
/// Menja podatke vozila. <see cref="Tip"/> mora biti isti kao tip postojećeg vozila (tip se ne menja).
/// </summary>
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
