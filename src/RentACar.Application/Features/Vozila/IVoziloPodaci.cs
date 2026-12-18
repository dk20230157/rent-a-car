namespace RentACar.Application.Features.Vozila;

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
