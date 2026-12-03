using RentACar.Application.Features.Vozila;
using RentACar.Application.Features.Vozila.CreateVehicle;
using RentACar.Application.Features.Vozila.UpdateVehicle;

namespace RentACar.Application.Dtos.Vozila;

/// <summary>
/// Telo zahteva POST /api/vozila i PUT /api/vozila/{id}. Id kod izmene dolazi iz putanje, ne iz tela.
/// </summary>
public record VoziloRequest(
    TipVozila Tip,
    string Marka,
    string Model,
    string Registracija,
    decimal DnevnaCena,
    int KategorijaVozilaId,
    int? BrojSedista,
    int? Nosivost)
{
    public CreateVehicleCommand ToCreateCommand() =>
        new(Tip, Marka, Model, Registracija, DnevnaCena, KategorijaVozilaId, BrojSedista, Nosivost);

    public UpdateVehicleCommand ToUpdateCommand(int id) =>
        new(id, Tip, Marka, Model, Registracija, DnevnaCena, KategorijaVozilaId, BrojSedista, Nosivost);
}
