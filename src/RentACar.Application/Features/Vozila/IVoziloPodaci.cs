namespace RentACar.Application.Features.Vozila;

/// <summary>
/// Polja vozila koja zajedno koriste <c>CreateVehicleCommand</c> i <c>UpdateVehicleCommand</c>,
/// da bi oba imala ista pravila validacije (<see cref="VoziloPodaciValidator{T}"/>).
/// </summary>
public interface IVoziloPodaci
{
    TipVozila Tip { get; }
    string Marka { get; }
    string Model { get; }
    string Registracija { get; }
    decimal DnevnaCena { get; }
    int KategorijaVozilaId { get; }
    int? BrojSedista { get; }
    int? Nosivost { get; }
}
