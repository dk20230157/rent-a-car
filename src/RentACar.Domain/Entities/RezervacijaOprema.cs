namespace RentACar.Domain.Entities;

public class RezervacijaOprema
{
    public int RezervacijaId { get; set; }
    public Rezervacija Rezervacija { get; set; } = null!;

    public int DodatnaOpremaId { get; set; }
    public DodatnaOprema DodatnaOprema { get; set; } = null!;

    public int Kolicina { get; set; }
    public decimal CenaPoDanu { get; set; }
}
